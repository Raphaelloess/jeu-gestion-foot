# Vérification : la liste des tests décidables et la spécification des étapes 1 et 2, état repris

Fiche de mission : `memoire/missions/2026-12-10-tests-et-spec-etapes-1-2.md` (huit critères).
Consigne : `memoire/seances/2026-12-10-verification-qualite-2/chef-bon-sens.md`, « CONSIGNE B », avec les mises à jour du CEO.
Livrables contrôlés, tels qu'enregistrés au dernier enregistrement du dépôt (`cd09603`, 13 h 31) :
- S = `specs/moteur-de-match/01-etapes-1-2.md` (1 427 lignes)
- T = `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (728 lignes)
- M = `specs/modele-de-donnees.md` (568 lignes)

Vérifié le 2026-12-10 par `qualite-verificateur`. Je constate, je ne corrige rien.

VERDICT : À REPRENDRE

De peu. Rien n'est faux dans les calculs, les sept fourchettes ni le compte. Deux écarts déclenchent le verdict selon la règle de la consigne, et chacun se règle par une phrase :

1. **Un point de la relecture technique n'est ni traité ni renvoyé : le moyen de vérification de R6** (S l.223). La note le classait parmi les moyens faibles (S l.118) ; la consigne de reprise du chef ne l'a pas repris, l'auteur non plus. R6 se vérifie par « les mêmes notes qu'avant » et par une relecture du code : les notes sont « cachées, toujours » (S l.1078) et Raphaël ne lit pas le code. Le critère 8 n'est donc pas tenu pour cette règle.
2. **La spécification et la liste des tests se contredisent sur des événements que des tests comptent.** R74 (S l.401) : « Tout ce qui dépend de lui [le gardien provisoire], buts compris, est hors des tests. » Or ses passes sont des événements `passe` comptés par `ETA1`, `ETA2`, `ETA4`, `SOU-C6a`, `SOU-C6b`, `SOU-C6c` (T l.159, l.357, l.374, l.390), et le point 22 de la spécification elle-même s'appuie dessus (S l.1355). Dans l'autre sens, `SOU-C1` écarte la cause `gardien` en citant R74 (T l.266).

Le critère 7 reste non rempli à la lettre : `design-technique` a relu l'état repris et conclut lui-même « à préciser, de peu » (S l.153), avec quatre endroits où un développeur devinerait encore.

Trois phrases à garder quel que soit le sort de ce verdict : les seuils sont des propositions de l'Équilibreur, pas des décisions ; ils héritent du NON VÉRIFIABLE des sources (`qualite/rapports/2026-12-10-verification-reperes-moteur.md`, et la fiche statistiques a été reprise depuis sans nouveau contrôle) ; `design-technique` a relu la reprise, mais en partie seulement (13 situations recalculées sur 42, liste des tests non relue : il l'écrit lui-même, S l.127).

## Ce que j'ai réellement fait

**Lu.**
- `memoire/contexte-jeu.md`, la fiche de mission, la consigne B en entier, les quatre fichiers de `memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/`.
- S en entier, sauf la colonne « Mécanisme modifié » du tableau des valeurs (l.830 à 1015), dont je n'ai extrait que le nom, la valeur de départ et l'unité. T en entier. M en entier.
- `conception/version-independant/07-le-moteur-de-match.md` en entier. Rien des chapitres 3 et 6.
- Fiche statistiques : « Le dénominateur », les lignes « Fourchettes » et « Classement » des indicateurs 1 à 6, les sections 2, 5 et 6, « Les sources lues ». Fiche tactique : « Les sources lues », « Vue d'ensemble », les effets de forme et de conséquence, « Ce que ça implique », « Ce qu'on n'a pas pu établir ».
- `technique/plan-technique.md`, **version 0.3** : « Le contrat du moteur de match », « Le journal de match », « Les seuils : un seul fichier ».
- `memoire/decisions/2026-12-10-que-construire-en-premier.md` : section « 6. Garde-fous » (l.589 à 607).

**Lancé** (python3, scripts rangés hors du dépôt dans `/tmp/verif-b/` ; recopiés en annexe).
- `vals.py` : lit le tableau des valeurs dans S. Affiche : `183 valeurs`, `32 domaines`, `tir` 22, `duel_aerien` 8, `remise` 3, `gardien_provisoire` 9, `passe` 19, `defense` 14.
- `ex.py` : refait les trois exemples à partir des règles et des valeurs lues par `vals.py`.
- `sit.py` : refait S02 pas à pas, S18, S19, et S13.
- `compte.py` : recompte les fiches de test, les tableaux du compte, les 90 règles et leurs moyens de vérification, Q1 à Q7.
- `c8.py` : suit les contrôles « Comment vérifier » de T et de M ; refait trois calculs à la main annoncés par T.
- `hist.py` : compare les versions enregistrées dans le dépôt (`git show`, lecture seule) avant et après reprise.
- Des recherches de mots (`grep`) dans S, T, M et le plan.

**Non fait.** Aucun lien ouvert, aucune simulation, aucun code du jeu. Mémoire utilisateur : non consultée ; aucun fait de ce rapport n'en vient.

## Constats

### Contrôle 0 : la reprise est faite

Les quatre fichiers de séance sont présents et complets. La relecture du Game Director et ses deux consignes de reprise y sont (`chef-game-director.md`, l.161 à 309). Chaque auteur a une section de reprise.

Fichiers touchés par la reprise, contrôlés dans l'historique du dépôt :

| Fichier | Qui | Ce que montre la comparaison des versions |
|---|---|---|
| S | `design-tactique` | 89 règles avant, 90 après (R90). 41 règles ont changé de texte, toutes citées dans sa section finale. Aucune valeur de départ changée ; quatre ajoutées (179 vers 183). Propositions Q1 à Q7 identiques. Il n'a pas touché à la note de relecture. |
| S, note en tête | `design-technique` | Paragraphe « APRÈS LA REPRISE » ajouté (S l.125 à 153) : 21 lignes, 11 « Levé », 10 « Levé sous réserve ». Hors de la note, pas un mot du corps n'a changé. |
| T | `design-equilibrage` | 22 fiches vers 23. Sept fourchettes identiques, sens identiques, M1 à M10 identiques sauf M8, « Écartés » identique. |
| M | `design-technique` | 493 lignes vers 568 ; suit la spécification reprise. |

`design-technique` a donc relu l'état repris, avec les limites qu'il écrit : exemples 1 et 2 et 13 situations refaits, 29 situations lues sans recalcul (dont S14, S22, S32), liste des tests non relue.

**L'écart signalé par l'auteur, constaté.** Le freinage ajouté à R8 (S l.231, marqué `[AV, point 21]`, point 21 en S l.1353) est une règle nouvelle, alors que la consigne de reprise disait « aucun mécanisme nouveau » et « jamais une règle ». Elle est écrite, sans valeur nouvelle. En dépendent : les durées de S01 et S10 ; S32 au cran 1 (S l.617) ; toute phrase « la pastille s'arrête sur sa cible » ; le critère d'acceptation 7 pour l'exemple 3, qui lit des positions de pastilles immobiles « au centimètre » (S l.1196) ; les quatre tests `EXE` et `SOU-C4a`, qui lisent des positions (T l.61). Je ne juge pas la règle.

### Contrôle 1 : les points de reprise (critère 7)

« Traité » : la réponse est écrite dans la règle. Je ne juge pas si c'est la bonne règle de jeu.

| Point | État | Où (règle, ligne du jour) | Ce qui reste |
|---|---|---|---|
| P1 | Traité | Notations, l.182 à 188 ; R27 l.279, R32 l.291, R42 l.311, R54 l.337 ; exemples 1 et 2 | Rien. Choix de construction, point 23 |
| P2 | Traité, un reste | R5, l.221 | Au pas 0 le tireur est « le plus proche du centre » (R65, l.376) alors que personne n'est encore posé : distance mesurée sur quoi ? (réserve de `design-technique`) |
| P3 | Traité | R1 l.203 à 211, R12 l.241 | Rien. S02 retombe à 48 m (contrôle 2) |
| P4 | Traité | R55 l.339, R56 l.341, tableau des événements l.1045, « Cas limites » l.1177 | Rien |
| P5 | Traité | R75 l.405, R76 l.410 | Rien |
| P6 | Traité | R82 l.423 | Rien |
| P7 | Traité | R1 opération 6 l.209, R70 l.393, R85 l.432, S35 l.623 | Rien |
| P8 | Traité | R71 l.395, R73 l.399 ; point 22 l.1355 | R71 et R73 ne portent pas la marque `[AV]` (contrôle 6) |
| P9 | Traité | R31 l.289, R61 l.360 | Voir « fin d'une situation », plus bas |
| P10 | Traité, un reste | R18 l.255 | R18 écrit `phase` « à chaque ballon mort » ; l'ordre de fin de période de R66 (l.383) n'en contient pas |
| P11 | Traité | R14 l.245, R57 l.349 à 350 | Rien |
| P12 | Traité | Tableau l.487 à 530 ; mise en place l.532 à 641 : 42 situations, 42 mises en place | Vocabulaire renvoyé à la Technique (demande 4, l.1243) |
| P13 a | Traité | `sorte`, l.1026, l.1048, l.1052 | Rien |
| P13 b | Traité | « Formes communes », l.1021 à 1022 | Rien |
| P13 c | Traité | `vise_but`, l.1025, l.1045 | Rien |
| P13 d | Traité | l.1023 à 1024 | Rien |
| P13 e | Traité | R66 l.383, l.1037 | Rien |
| P13 f | Traité, un reste | R29 l.283 | R26 déplace une cible sans porter de motif |
| P14 | Traité | R88 l.456 à 460 | Rien |
| P15 | Traité, un reste | « Cas limites » l.1178 : onze lignes, chacune dans sa règle | R54 : à quel pas la ligne `tir` est écrite quand la trajectoire ne coupe jamais le plan du but |
| T1 | Traité, renvoyé à Raphaël | R90 l.463 ; point 20 l.1351 | — |
| T2 | Renvoyé à la Technique | Demande 12, l.1254 | Absente du plan 0.3 |
| T3 | Renvoyé à la Technique | Demande 13, l.1255 ; Notations l.197 | Absente du plan 0.3 |
| T4 | Traité | l.1022 | Rien |
| T5 | Traité, et renvoyé | l.1018 ; demandes 1 et 17 | `equipe` écrit dans 15 lignes du tableau ; `centre` et `degagement` l'ont par renvoi (« Comme `passe` ») |
| T6 | Renvoyé à la Technique | Demande 14, l.1256 | Noms des trois clés de `carte_de_valeur` non donnés |
| Deux allures sans valeur | Traité | `remise.allure` (R66), `gardien_provisoire.allure` (R68) | Rien |
| Quatre nombres en dur | Traité | `tir.eventail_contre`, `duel_aerien.base` ; coupure de z et huit candidats de R27 déclarés fixes (l.194, l.279, l.828) | Rien |
| Unité de `gardien_provisoire.niveau` | Traité | « points d'attribut » | Rien |
| R57 non marquée | Traité | `[AV]`, l.343 ; point 8, l.1317 | Rien |
| Moyens faibles : R35, R49, R45 | Traité | S21 (l.297), S41 (l.325), S40 (l.317) | Rien |
| Moyen faible : R51 | Renvoyé à la Technique | S42, « tirages imposés », demande 4 (l.331) | — |
| Moyens faibles : R22, calque de R34 | Renvoyé à la Technique | Demandes 12 et 14 (l.269, l.295) | — |
| **Moyen faible : R6** | **Non traité, non renvoyé** | l.223, inchangée | Voir verdict, point 1 |
| Critères d'acceptation 3, 4, 7 | Traité | l.1192, l.1193, l.1196 | Rien |
| Quatre écarts de lecture pour l'Équilibreur | Traité | T l.116 à 120 (passe `recue`), T l.99 (séquence), T l.124 (joueur de champ), « Dépend de » des quatre `EXE` | Rien |
| Demandes du Game Director, reprise 1, a à j | Traité | Section finale à trois tableaux, l.1359 à 1423 | L'écart R8 est déclaré par l'auteur |
| Demandes du Game Director, reprise 2, 1 à 12 | Traité | T l.700 à 728, 21 lignes | Rien |

Bilan : un point non traité (R6) ; quatre points traités avec un reste (P2, P10, P13 f, P15), que `design-technique` nomme lui-même et qui ne sont renvoyés à personne d'autre que l'auteur, alors qu'aucune autre reprise n'est prévue.

**Un reste que j'ajoute (P9, P12).** R61 écrit la ligne `conduite` « quand elle se termine » (l.360). S18 au cran 1 (durée 10 pas), S15 et S20 annoncent une ligne `conduite` alors que le porteur conduit encore à la fin de la situation. Rien ne dit si la fin d'une situation ferme les événements en cours comme une fin de période. La différence entre les deux variantes de S18 reste lisible sans cela (ligne `tir` présente ou absente).

### Contrôle 2 : les exemples chiffrés

Refaits à la machine, à partir des règles et du tableau des valeurs. Convention de repère appliquée telle qu'écrite après reprise (angle positif vers la gauche du joueur).

| Étape | Valeur écrite | Recalculée | Verdict |
|---|---|---|---|
| Ex. 1, 1 : pression | 0,25 | 0,25 | Juste |
| Ex. 1, 2 : V et Vadv de A7, A10, A6 | 0,0608 ; 0,0750 ; 0,1052 ; 0,0357 ; 0,0659 ; 0,0532 | 0,0607(5) ; 0,0750 ; 0,1052 ; 0,0357 ; 0,0659 ; 0,0532 | Juste |
| Ex. 1, 3 : passe vers A10 | d 17,0 ; 2,72 ; f 0,094 ; p 0,751 ; note 0,0701 | 17,0 ; 2,718 ; 0,0941 ; 0,7509 ; 0,0701 | Juste |
| Ex. 1, 4 : passe vers A6 | d 18,68 ; f 0 ; p 0,788 ; note 0,0406 | 18,68 ; 0 ; 0,7879 ; 0,0406 | Juste |
| Ex. 1, 6 : conduites | 0,0143 ; 0,0370 ; −0,0185 | 0,0142(5) ; 0,0370 ; −0,0185 | Juste |
| Ex. 1, 7 : temporisation | 0,0268 | 0,0268 | Juste |
| Ex. 1, 8 : bruit, écart | 0,0075 ; 0,0295 | 0,0075 ; 0,0295 | Juste |
| Ex. 1, 9 : E, angle, vitesse | 1,25 ; +2,0° ; 13,96 | 1,25 ; 2,0 ; 13,964 | Juste |
| Ex. 1, 10 : trajet | 1,31 s, 14 pas ; 0,59 m ; 65,0° ; 2,67 m | 1,309 s, 14 pas ; 0,593 ; 64,94 ; 2,672 | Juste |
| Ex. 1, 11 : contrôle | 0,95 | 0,95 | Juste |
| Ex. 2, 1 | θ 25,77 ; p 0,238 ; note 0,200 | 25,769 ; 0,2377 ; 0,1996 | Juste |
| Ex. 2, 2 et 3 | y −2,66 ; 23 m/s ; 9,44° ; 16,22 m ; 3,53° | −2,66 ; 23 ; 9,439 ; 16,220 ; 3,528 | Juste |
| Ex. 2, 4 : sans erreur | vol 0,707 s ; portée 2,626 ; but | 0,7065 ; 2,6262 ; but (2,66 > 2,626) | Juste |
| Ex. 2, 5 : z1 +0,5, z2 +1,0 | y −2,09 ; h 1,85 ; 0,706 s ; portée 2,624 ; arrêt | −2,089 ; 1,846 ; 0,7061 ; 2,6245 ; arrêt | Juste |
| Ex. 2, 5 : contre-épreuve z1 −0,5 | 3,24 m, but | 3,238 m ; portée 2,658 ; but | Juste |
| Ex. 2, 6 : z2 +1,7 | h 2,449 ; non cadré | 2,448 ; non cadré | Juste (une unité du dernier chiffre) |
| Ex. 3, 1 à 3 | +15,75 ; +10 ; ū 59,95 ; 44,09 / 47,99 / 63,59 / 80,49 ; 51,41 / 53,51 / 61,91 / 71,01 | identiques | Juste |
| Ex. 3, 5 | 32,50 et 17,50 ; 15,60 et 8,40 ; 7,80 et 4,20 | identiques | Juste |
| Ex. 3, 6 | 13,75 m/s ; 1,17 s ; 2,15 s et 0,98 s ; 1,56 s et 0,40 s | 13,748 ; 1,165 ; 2,146 et 0,981 ; 1,565 et 0,400 | Juste |

Aucune étape fausse. Après reprise, l'étape 5 de l'exemple 2 donne bien un arrêt, et l'auteur a changé le tirage plutôt que la convention.

| Situation | Annoncé | Recalculé | Verdict |
|---|---|---|---|
| S02 (P3) | arrêt à 48 m au pas 80 | 48,0 m au pas 80, avec la moyenne des deux vitesses ; 48,6 et 47,4 avec les deux autres lectures | Juste |
| S18, cran 5 | tir 0,2308 contre conduite 0,2056 | 0,2308 ; 0,2056 ; écart 0,025 pour un bruit de 0,005 au plus | Juste |
| S18, cran 1 | tir 0,0025, il conduit | 0,0025 ; conduite 0,2056 | Juste |
| S19, cran 5 | centre 0,2151 contre passe vers A10 0,1918 | 0,2151 ; 0,1918 (les autres options sont plus basses) | Juste |
| S19, cran 1 | centre 0,1551, il passe | 0,1551 ; 0,1918 | Juste |
| S19, deux partenaires | 0,192 contre 0,177 | 0,1918 ; 0,1771 | Juste |
| S13 (non refaite par l'Équilibreur) | 0,0118 ; 0,0344 ; temporisation 0,0253 | identiques | Juste |
| S42, sous pression | [−1,81 ; 2,27] | [−1,806 ; 2,271] | Juste |

Trois calculs à la main annoncés par T, refaits : pas de duel aérien sous 32,1 m (32,08) ; relance « longue » de S14 à 31,4 m (31,36) ; « environ trois tirs sur quatre cadrés » dans l'exemple 2 (0,77 sur 400 000 tirages). Justes.

### Contrôle 3 : les seuils et les sens (critère 2)

| Test | T, fiche et tableau récapitulatif | Fiche statistiques, section 5 (l.375 à 384) | Section 1, « Fourchettes » | Section 2 | Identique |
|---|---|---|---|---|---|
| `ETA1` | 850 à 950 passes par match | 850 à 950, Établi | l.97, Établi | Établi | Oui |
| `ETA2` | 77 à 86 % | 77 à 86 %, Établi, borne basse contestée | l.121 | Établi, borne basse contestée | Oui |
| `ETA3` | 23 à 28 tirs par match | 23 à 28, Établi | l.144 | Établi | Oui |
| `ETA4` | 2,5 à 3,4 tirs pour 100 passes | 2,5 à 3,4, Établi | l.146, « Établi par calcul » | Établi | Oui |
| `ETA5` | 13,5 à 17 fautes par équipe et par match | 13,5 à 17, Établi dans le réel | l.196 | Établi dans le réel, mesurabilité à valider | Oui |
| `FRA1` | 35 à 41 % | 35 à 41 %, Établi | l.161 | Établi, comparaison fragile | Oui |
| `FRA2` | 7,5 à 8,5 points | 7,5 à 8,5, Établi, second chiffre par calcul | l.183 | Établi, second chiffre par calcul | Oui |

Sept sur sept, bornes et unités. Aucune fourchette ne vient d'une ligne « à vérifier ». Aucune n'a bougé à la reprise.

**Autres chiffres de football écrits dans T ou S.**

| Chiffre | Où | Origine | Sert à |
|---|---|---|---|
| 55 à 58 minutes ; 56 (28 par période) | T l.157 ; S R4, Q6 | Fiche statistiques l.78, Établi | Condition de `ETA1`, valeur de départ d'une durée |
| 72 à 77 % | T l.172 | l.375, réserve de la ligne Établi | Mention, pas un seuil |
| 4,5 à 6,5 % | T l.189 | l.379, « n'est pas établie » | Écart connu, pas un seuil |
| 4,7 à 5,4 ; 11,5 à 14 ; 42 à 46 % | T, « Écartés » | l.144, l.145, l.161 | Indicateurs écartés |
| **32 mètres** ; 30 mètres | T, M7, `SOU-C6a` | l.390, **ligne « à vérifier », À VALIDER PAR RAPHAËL** | Définition de mesure d'un test de sens, pas un seuil ; T le dit |
| **« deux à trois fois plus hauts »** | S, Q2, l.1276 | Sans renvoi propre ; cohérent avec « 85 à 235 duels » (l.411, à vérifier) | Argument d'une option, ni mesure ni seuil |
| Dimensions du but, de la surface, du six mètres | S l.647 | Sans origine dans une fiche de recherche ni dans le doc (qui ne donne que 105 sur 68) ; déclarées « données du terrain » | Géométrie |

**Les seize tests de sens.** Sens et statut comparés à la « Vue d'ensemble » de la fiche tactique (l.61 à 75) : conformes pour les neuf `SOU` (C1, C4, C5, C6, C9 : « sens sourcé »), les trois `NSO` (C2, C8, C10 : « sens seulement ») et `EXE-F1`, `EXE-F2a`, `EXE-F2b` (« mesure sourcée, pas sens sourcé »).

**`EXE-F3`, écart de formulation.** T l.518 : « La fiche dit le sens sourcé, sur des sources minces. » Le sens que la fiche source (S18, S19, S20, fiche tactique l.100) est « plus étalée avec le ballon que sans ». Le test mesure autre chose : plus large quand la largeur demandée augmente, ce que la fiche n'appuie d'aucune source. La moitié sourcée est justement celle que T écarte (T l.658). Le test est classé « exécution », pas « sens appuyé par une source » : le compte n'en dépend pas.

**M1 à M10** : toutes sous le titre « choix de méthode », aucune présentée comme un repère du football. Remarque de forme : le chapeau promet « l'autre option » pour chacune ; M2, M4, M5, M6 et M8 n'en donnent pas. Calculs de M3 refaits : un demi dix fois de suite = 1 sur 1 024 ; neuf sur dix ou mieux = 11 sur 1 024.

**Buts.** Aucune des 23 formules ne lit `but`, `arret`, une conversion ou un arrêt.

### Contrôle 4 : le compte (critère 3)

Recompté sur les 23 fiches, pas sur le tableau.

| Classe | Fiches | Indicateurs ou effets | En tête de T | Tableau récapitulatif |
|---|---|---|---|---|
| Établis | 5 | 4 (passes, passes réussies, tirs, fautes) | 5 et 4 | 5 lignes `ETA` |
| Fragiles | 2 | 2 | 2 et 2 | 2 `FRA` |
| Sens appuyé par une source | 9 | 5 (C1, C4, C5, C6, C9) | 9 et 5 | 9 `SOU` |
| Sens sans source | 3 | 3 | 3 et 3 | 3 `NSO` |
| Exécution | 4 | 3 (F1, F2, F3) | 4 et 3 | 4 `EXE` |
| Total | 23 | 17 | 23 et 17 | 23 |

Le compte de tête colle aux fiches. Les quinze lignes de « Ce que devient le compte » : additions refaites, toutes justes. Fin de l'étape 1 : 20 (les trois fiches d'étape 2 sont `ETA5`, `NSO-C8`, `NSO-C10`). Repli : 14 + 2 + 7 = 23.

**Compte (a) : tests comptés décidables que le journal du plan 0.3 ne permet pas encore de calculer.** Cinq : `SOU-C4a` (champs `ligne_defensive` et `ligne_du_milieu`, demande 12, et point 20) et les quatre `EXE` (champ `gardien`, demande 13). La spécification les demande, le plan ne les porte pas. La tête de T le dit (T l.22, l.32) : 23, ou 18 sans ces deux demandes.

**Compte (b) : parmi les sept tests chiffrés, ceux dont la fiche dit elle-même qu'un rouge est attendu ou n'apprend rien, ou qu'un vert ne prouve qu'un réglage.** Trois : `ETA5` (« un total sous le minimum est attendu et n'apprend rien », T l.219) ; `FRA1` (« un VERT prouve donc un réglage », T l.236) ; `FRA2` (« un ROUGE par le bas est donc attendu et n'apprendrait rien », T l.254). Ceux-là mis à part, il reste **quatre tests sur trois indicateurs** (`ETA1` à `ETA4`), dont `ETA4` est le rapport de `ETA3` à `ETA1`, et **deux** (`ETA2`, `ETA4`) si Q6 n'est pas validée. C'est sous cinq, et la tête de T le dit (T l.18).

### Contrôle 5 : les trois fichiers ensemble, et le contrat (critère 6)

**Concordance refaite pour les 23 tests.** Chaque genre, chaque champ et chaque issue d'une formule se lit sous le même nom dans le tableau « Sortie » de S (l.1034 à 1052) et dans M (6.1 à 6.4) : 23 « oui ». Les trois champs d'en-tête (`gardien`, `ligne_defensive`, `ligne_du_milieu`) se lisent dans S (l.1056, demandes 12 et 13) et dans M (6.1). Aucun nom d'une formule n'est absent de S ou de M.

**Ce que la reprise a changé, et qui suit.**

| Changement | S | T | M |
|---|---|---|---|
| Issue `sans_suite` du `tir` | R56, l.1045 | `ETA3`, `ETA4`, `FRA1`, `SOU-C9`, « tir jugé » | 6.4, section 7 |
| `sorte` remplace `type` | l.1026 | `NSO-C8`, `NSO-C10` ; `type` n'est plus dans aucune formule | 6.4 ; `type` absent de 6.4 |
| `equipe`, équipe du `joueur` | l.1021 | « Équipe d'un événement », `NSO-C10` | 6.3 |
| Gardien et lignes dans l'en-tête | l.1056 | « Joueur de champ », `SOU-C4a`, les quatre `EXE` | 6.1 |
| `vise_but`, `pour`, deux motifs, 183 valeurs, R90 | oui | sans objet | oui |

**R74, contrôlé comme demandé : contradiction confirmée.** Voir verdict, point 2. `FRA1` dépend aussi du gardien provisoire par le point visé (R42), et T l'écrit (l.237).

**`gardien`, deux formes : confirmé, sans contradiction entre les trois fichiers.** Dans le fichier d'un joueur, `gardien` vaut oui ou non (S l.654, M 4.1) ; dans l'en-tête du journal, c'est un numéro (S l.1255, M 6.1, T l.124). Les trois fichiers disent la même chose ; c'est un même nom pour deux types dans deux fichiers. M le note « à surveiller » (M l.523).

**Contrat.** Les cinq champs communs sur chaque événement : oui (S l.1018). « Commun » ou « Agents seulement » : 17 lignes sur 17, et la `trame`. Réglages reçus et non lus : listés (S l.767 à 791), forme fixée (R88). Liste des gestes : confirmée, dix réponses, deux retraits écrits (S l.1225 à 1236).

**Demandes à la Technique que le plan 0.3 n'a pas reprises : toutes, de 1 à 17.** Le plan ne contient ni `equipe`, ni `pas_fin`, ni `sorte`, ni les champs d'en-tête demandés.

| Demande | Tests qui en dépendent |
|---|---|
| 12 (lignes dans l'en-tête) | `SOU-C4a` |
| 13 (gardien dans l'en-tête) | `EXE-F1`, `EXE-F2a`, `EXE-F2b`, `EXE-F3` |
| 1 et 17 (`equipe`) | Seize tests par équipe (les neuf `SOU`, `NSO-C2`, `NSO-C10`, les quatre `EXE`, `FRA2`), si l'Architecte ne confirme pas qu'un champ propre suffit |
| 2 (`pas_fin`) | `SOU-C4a` |
| 4 (situations, tirages imposés) | Aucun test ; les 42 situations et le moyen de R51 |
| 3, 14 | Aucun test ; la visionneuse |
| Hors demandes : un lot à deux scénarios (plan, « Les seuils », point laissé ouvert) | Les seize tests de sens et d'exécution (T l.557 à 569) |

### Contrôle 6 : le périmètre, et « le moteur produit le résultat » (critère 4)

| Section du chapitre 7 (étapes 3 à 7) | Dans les règles R1 à R90 |
|---|---|
| Appels | Absent. R32 : « n'existe pas avant l'étape 3 » |
| Règles d'occupation, liens, circuits, rotations, règles sur mesure, propagation | Absents |
| Pressing, plan de pressing | « Presser » est un des quatre choix du défenseur désigné (R75, R76, `[É2]`), que le chapitre 7 range dans « Duels et défense ». R76 : « le plan de pressing collectif n'arrive qu'à l'étape 4 » |
| Transitions | Absent. R18 `[AV]` : « n'existe pas avant l'étape 4 » |
| Coups de pied arrêtés | Remises simplifiées, R63 et R65 à R67, toutes `[Q4]` ; ni corner ni penalty |
| Vrai gardien | Gardien provisoire, R68 à R74. Annoncé remplacé à l'étape 7 : oui, deux fois (S l.171, R74) |

**Une règle à la frontière sans marque : R71 (et R73).** « La relance suit la consigne » est une ligne de la section « Gardien » du chapitre 7, donc de l'étape 7. R71 fait lire `relance.type` au gardien provisoire. Le point existe (point 22, S l.1355), mais ni R71 ni R73 ne portent `[AV]`, alors que R8, R57 et R90 le portent pour leurs points. Même remarque, plus légère, pour R68 à R73 et le point 16.

**Mots cherchés dans les règles** : score, statistique, seuil, cible, moyenne, corrige, compense, temps restant, nombre de buts. Quatre résultats, lus : R6 (l'interdit) ; R12 (moyenne de deux vitesses du ballon) ; R35 et R80 (`degagement.pression_min` et `tacle.seuil`, des valeurs de réglage d'une décision, pas des seuils de test). R4 lit un compteur de temps de ballon en jeu pour arrêter la période ; sa valeur de départ est prise dans une fourchette de la Recherche, et c'est dit et marqué `[Q6]`. R64 : « aucune règle ne lit le nombre de buts ». **Aucune règle ne lit un score, une mesure du match ou un seuil de test.**

### Contrôle 7 : règles fixes, et critères 1, 5, 8 par comptage

- **Vrais noms.** Relevés dans « Les sources lues » des deux fiches (fournisseurs, compétitions, clubs, pays) et cherchés dans `specs/` : aucun résultat.
- **Rien d'affiché qui soit un attribut ou une note** : S l.1078 à 1080, critère 10 (l.1199).
- **Critère 1** : 23 fiches, 23 complètes (identifiant et étape, mesure, scénario, nombre de matchs, repère ou sens, origine, solidité, règle vert ou rouge, écart connu, moteurs, dépendances, ce que Raphaël lance).
- **Critère 5** : Q1 à Q7 ont chacune proposition, autre option, effet sur les tests, règles qui tomberaient.
- **Critère 8** : 90 règles, 90 avec une étape et un « (V : … ) ». Par comptage seulement ; l'exception est R6 (verdict, point 1). Trois moyens attendent la Technique, et c'est écrit (R22, R34, R51).
- **Choix que le doc ne tranche pas et qui ne sont pas dans « À VALIDER PAR RAPHAËL ».**
  1. S : la conduite, la temporisation, le centre, le dégagement et le contrôle existent dès l'étape 1, alors que le chapitre 7 dit « passes et tirs ». Confirmé à la Technique (S l.1228), pas porté à Raphaël.
  2. T : « passe réussie » ne lit pas `controle` ; un tir `sans_suite` compte comme un tir, sauf dans `FRA1`. Écrits clairement (T l.116 à 123), mais absents de la liste « À VALIDER » de T.

### Contrôle 8 : les « Comment vérifier », suivis comme Raphaël

- **T, quatre contrôles** (l.693 à 698) : suivables sans code, et ils tombent juste (sept fourchettes ; 5, 2, 9, 3, 4 ; une ligne « demande 12 » ; les 21 noms lus tels quels dans le tableau « Sortie » ; `type` dans aucune formule).
- **M, section 10, quatre contrôles** : suivables, et justes (17 champs ; 17 événements ; 22, 8, 3, 9, 19, 14 et 183 ; `type` absent de 6.4). Une gêne : le contrôle 2 dit « `equipe` dans chacun des dix-sept » ; Raphaël le lira dans quinze lignes, `centre` et `degagement` disant « Comme `passe` ».

## À reprendre

| N° | Auteur | Où | Ce qui ne va pas | Ce qui est attendu |
|---|---|---|---|---|
| 1 | `design-tactique` | R6, S l.223 | Moyen de vérification fondé sur des notes cachées et sur une relecture du code | Un moyen que Raphaël constate (ligne, pastille, nombre affiché), ou la phrase « aucun moyen pour Raphaël, relecture du code par la Qualité » |
| 2 | `design-tactique` | R74, S l.401 | « Tout ce qui dépend de lui est hors des tests » contredit le point 22 et six tests | Une phrase qui dit ce qui est hors des tests (buts, arrêts) et ce qui ne l'est pas (ses passes). Puis `design-equilibrage` aligne la raison donnée dans `SOU-C1` (T l.266) |
| 3 | `design-tactique` | R71, R73 | Dépendent du point 22 sans marque | `[AV, point 22]` |
| 4 | `design-tactique` | R5 et R65 ; R18 et R66 ; R29 et R26 ; R54 et R56 | Les quatre restes nommés par `design-technique` (S l.153) | Une phrase chacun |
| 5 | `design-tactique` | « Conventions communes », S l.536 | Fin d'une situation : les événements en cours sont-ils fermés ? | Une phrase ; sinon revoir « ligne `conduite` » en S15, S18, S20 |
| 6 | `design-tactique` | Demande 14 | Noms des trois clés de `carte_de_valeur` | Les trois noms |
| 7 | `design-equilibrage` | `EXE-F3`, T l.518 | « La fiche dit le sens sourcé » : c'est l'autre moitié de F3 | Dire que le sens mesuré tient à la définition du réglage, comme F1 et F2 |

Rien à reprendre dans M.

## À VALIDER PAR RAPHAËL

1. **La lecture du compte pour le garde-fou « moins de cinq tests : retour au board »** (décision du board, l.592). Les comptes établis ici : 23 tests écrits ; 18 tant que la Technique n'a pas repris les demandes 12 et 13 ; en repères chiffrés, sept tests, dont trois que leur propre fiche dit peu parlants, reste quatre tests sur trois indicateurs, deux sans Q6. Je ne tranche pas.
2. **Le freinage (point 21)**, ajouté hors consigne : l'accepter ou non. Ce qui en dépend est au contrôle 0.
3. Les points 20, 22 et 23, et l'interception dès l'étape 1 (point 8, R57).
4. Proposition, à valider : porter à Raphaël les deux choix relevés au contrôle 7 (options du porteur dès l'étape 1 ; définitions de « passe réussie » et du tir `sans_suite`).
5. La borne de la passe longue (32 ou 30 mètres), déjà posée par la Recherche.

## Besoin d'une autre équipe

- **Technique** : le plan 0.3 ne porte aucune des demandes 1 à 17, ni la façon de jouer un lot à deux scénarios. Tableau au contrôle 5. À trancher avec elle : `gardien`, un nom pour deux types.
- **Recherche, puis Qualité** : les sources restent NON VÉRIFIABLES, et la fiche statistiques a été reprise depuis le dernier contrôle sans être revérifiée.
- **Chef de la Conception** : dire qui règle les sept phrases ci-dessus, puisque la reprise était annoncée unique.

## Comment vérifier ce rapport sans lire de code

1. Ouvrir S, chercher « R6. » : lire la parenthèse « (V : … ) ». Puis chercher « Caché, toujours » : les notes y figurent.
2. Dans S, chercher « R74. » et lire sa dernière phrase. Dans T, chercher « Les relances du gardien provisoire comptent ».
3. Dans S, chercher « APRÈS LA REPRISE » : un tableau de 21 lignes, puis « à préciser, de peu ».
4. Ouvrir la fiche statistiques, section 5, et le « Tableau récapitulatif » de T : comparer les sept premières lignes.
5. Dans le tableau récapitulatif de T, compter les lignes par préfixe : 5, 2, 9, 3, 4.
6. Dans S, chercher « R71. » : pas de `[AV]` au début de la règle, alors que le point 22 existe plus bas.

Les calculs se refont avec les scripts de l'annexe (`python3 -I ex.py`, `python3 -I sit.py`) : chaque ligne affichée correspond à une ligne des tableaux du contrôle 2.

## Ce que ce rapport ne couvre pas

- Les sources de la Recherche : aucun lien ouvert. Ce n'est pas ce qui fait le verdict.
- Les 183 valeurs de départ, la qualité du football produit par les règles, les réponses à donner à Q1 à Q7.
- Trente-six situations sur 42 : non recalculées (dont S14, S22, S32, que l'auteur dit les moins sûres et que `design-technique` n'a pas refaites non plus). Recalculées : S02, S13, S18, S19, et S41 et S42 par les exemples 1 et 2.
- La fidélité suivie aux chapitres 3 et 6 du doc : non contrôlée.
- La colonne « Mécanisme modifié » du tableau des valeurs : non lue ligne à ligne.
- Le critère 8 : contrôlé par comptage ; je n'ai pas jugé un à un les 90 moyens de vérification.

## Annexe : les commandes lancées

Scripts écrits pour ce contrôle, rangés hors du dépôt (`/tmp/verif-b/`), lancés avec `python3 -I <fichier>`. Ils lisent les livrables et n'écrivent rien. `compte.py`, `c8.py` et `hist.py` ne font que compter et comparer des textes ; ils ne sont pas recopiés ici.

### `vals.py` : lit le tableau des valeurs de réglage

```python
import re,sys
def charger(chemin='/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md'):
    V={}
    lignes=open(chemin,encoding='utf-8').read().split('\n')
    deb=[i for i,l in enumerate(lignes) if l.startswith('### Les valeurs de réglage du moteur')][0]
    fin=[i for i,l in enumerate(lignes) if l.startswith('### Sortie : les événements du journal')][0]
    for l in lignes[deb:fin]:
        m=re.match(r'\| `([a-z_]+\.[a-z_0-9]+)` \| ([^|]+) \| ([^|]+) \|',l)
        if m:
            nom=m.group(1); brut=m.group(2).strip()
            v=float(brut.replace(' ','').replace('\xa0','').replace(' ','').replace(',','.').replace('−','-'))
            if nom in V: print('DOUBLON',nom)
            V[nom]=v
    return V
if __name__=='__main__':
    V=charger()
    print(len(V),'valeurs')
    from collections import Counter
    c=Counter(k.split('.')[0] for k in V)
    print(len(c),'domaines'); print(dict(c))
```

### `ex.py` : les trois exemples

```python
import sys; sys.path.insert(0,'/tmp/verif-b')
from vals import charger
from math import *
V=charger()
def b(x,a,c): return max(a,min(c,x))
def b01(x): return b(x,0,1)
def bP(x): return b(x,V['bornes.probabilite_min'],V['bornes.probabilite_max'])
def dist(a,c): return hypot(a[0]-c[0],a[1]-c[1])
def dseg(J,A,B):
    ax,ay=A;bx,by=B;jx,jy=J
    L2=(bx-ax)**2+(by-ay)**2
    t=0 if L2==0 else b(((jx-ax)*(bx-ax)+(jy-ay)*(by-ay))/L2,0,1)
    return hypot(jx-(ax+t*(bx-ax)),jy-(ay+t*(by-ay)))
BUT=(105,0); MONBUT=(0,0)
def Val(P,but=BUT):
    d=dist(P,but); par=max(0,1-d/V['valeur.portee'])
    return max(V['valeur.plancher'],V['valeur.max']*par**2)
def rot(d,a):  # convention Notations: (du cos a + dv sin a ; -du sin a + dv cos a)
    a=radians(a); return (d[0]*cos(a)+d[1]*sin(a), -d[0]*sin(a)+d[1]*cos(a))
n=0.5
print("=== EXEMPLE 1 ===")
A7=(50,0);A10=(65,8);A6=(55,18);B6=(52.4,-1.8)
pr=min(1,max(0,1-dist(A7,B6)/V['pression.rayon']))
print("1 dist B6",round(dist(A7,B6),3),"pression",round(pr,4))
for nom,P in (('A7',A7),('A10',A10),('A6',A6)):
    print("2",nom,"d but adv",round(dist(P,BUT),2),"V",round(Val(P),4),"d son but",round(dist(P,MONBUT),2),"Vadv",round(Val(P,MONBUT),4))
w=V['decision.poids_risque']
def passe(D,nom):
    d=dist(A7,D); ds=dseg(B6,A7,D); f=b01(1-ds/V['passe.couloir_ouvert'])
    p=bP(V['passe.reussite_base']-V['passe.perte_par_metre']*d-V['passe.perte_ligne']*f-V['passe.perte_pression']*pr+V['passe.gain_technique']*(n-0.5))
    note=Val(D)*p-w*(1-p)*Val(D,MONBUT)
    print("passe",nom,"d",round(d,2),"dseg",round(ds,3),"f",round(f,4),"p",round(p,4),"note",round(note,4)); return note
n10=passe(A10,'A10'); n6=passe(A6,'A6')
print("5 lobee min",V['passe.lobee_distance_min'],"tir max",V['tir.distance_max'],"d but",dist(A7,BUT),"centre: |v|>=",V['centre.largeur_min'],"u>=",V['centre.hauteur_min'],"degagement pression_min",V['degagement.pression_min'])
dirbut=(1,0)
notes=[]
for nom,a in (('vers but',0),('droite',-V['conduite.angle_lateral']),('gauche',+V['conduite.angle_lateral'])):
    d=rot(dirbut,a); D=(A7[0]+V['conduite.distance']*d[0],A7[1]+V['conduite.distance']*d[1])
    ds=dseg(B6,A7,D); fD=b01(1-ds/V['conduite.espace_libre'])
    p=bP(1-V['conduite.perte_fermeture']*fD-V['conduite.perte_pression']*pr)
    note=Val(D)*p-w*(1-p)*Val(A7,MONBUT)
    notes.append(note)
    print("6 conduite",nom,"D",(round(D[0],2),round(D[1],2)),"dseg",round(ds,3),"fD",round(fD,4),"p",round(p,4),"V(D)",round(Val(D),4),"note",round(note,4))
p=bP(1-V['temporisation.perte_pression']*pr); nt=Val(A7)*p-(1-p)*Val(A7,MONBUT)
print("7 tempo p",p,"note",round(nt,4))
br=V['decision.bruit']*(1-n)+V['decision.bruit_pression']*pr*(1-n)
allnotes=sorted([n10,n6,nt]+notes,reverse=True)
print("8 bruit max",br,"ecart 2 meilleures",round(allnotes[0]-allnotes[1],4), "ecart>2*bruit ?",allnotes[0]-allnotes[1]>2*br)
E=(1+V['execution.part_pression']*pr)*(1+0)*(V['execution.base_technique']-n)
ang=0.8*V['passe.erreur_angle']*E
d=dist(A7,A10); v0=min(V['passe.vitesse_max'],sqrt(V['passe.vitesse_arrivee']**2+2*V['ballon.frottement']*d))
print("9 E",E,"angle",ang,"v0",round(v0,3))
t=(v0-V['passe.vitesse_arrivee'])/V['ballon.frottement']
u=((A10[0]-A7[0])/d,(A10[1]-A7[1])/d); ur=rot(u,ang)
fin=(A7[0]+d*ur[0],A7[1]+d*ur[1])
print("10 temps",round(t,3),"s ; ecart a A10 a 17 m: 17*sin",round(17*sin(radians(ang)),3),"corde",round(dist(fin,A10),3),"| B6 du cote de la rotation ?")
# cote: produit pour savoir si rotation rapproche de B6
far=(A7[0]+60*ur[0],A7[1]+60*ur[1]); far0=(A7[0]+60*u[0],A7[1]+60*u[1])
print("   dist B6 a ligne voulue",round(dseg(B6,A7,far0),3),"a ligne reelle",round(dseg(B6,A7,far),3), "angle B6/ligne voulue",round(degrees(asin(dseg(B6,A7,far0)/3.0)),2))
# simulation R12 pas a pas
vit=v0; pos=0; pas=0
while pos<17-1e-9 and vit>0:
    nv=vit-V['ballon.frottement']*0.1
    pos+=0.1*(vit+nv)/2; vit=nv; pas+=1
    if pas==1: print("   apres pas 1: parcouru",round(pos,3),"; point le plus proche de B6 sur la ligne a",round(3.0*cos(radians(63.0)),3),"m du passeur")
print("   pas pour atteindre 17 m:",pas,"vitesse",round(vit,3))
print("   reaction B6",V['anticipation.reaction_max']*(1-n),"s")
pc=bP(V['controle.reussite_base']-V['controle.perte_vitesse']*max(0,12-V['controle.vitesse_facile'])+V['controle.gain_technique']*(n-0.5))
print("11 p controle",pc)

print("=== EXEMPLE 2 ===")
T=(89,0); dbut=dist(T,BUT)
theta=2*degrees(atan(3.66/dbut)); theta_c=min(theta,V['tir.angle_plein'])
k=V['tir.perte_par_metre']*(1-0*V['tir.part_tirs_de_loin'])
p=bP(V['tir.reussite_base']-k*dbut-V['tir.perte_angle']*(1-theta_c/V['tir.angle_plein'])+V['tir.gain_technique']*(n-0.5))
note=V['tir.valeur']*p-V['tir.cout_echec']*(1-p)
print("1 theta",round(theta,3),"p",round(p,4),"note",round(note,4))
vv=3.66-V['tir.marge_poteau']; hv=V['tir.hauteur_visee']; vt=V['tir.vitesse_plancher']+n*V['tir.vitesse_etendue']
print("2 vise v",vv,"-> y journal (sens +1) =",-vv,"h",hv,"vitesse",vt)
a0=degrees(atan(vv/dbut)); dsol=hypot(dbut,vv); el0=degrees(atan(hv/dsol))
print("3 angle",round(a0,3),"(convention: ",round(-a0,3),") dsol",round(dsol,3),"elev",round(el0,3))
def tir(z1,z2,E=1.0):
    a=-a0+z1*V['tir.erreur_angle']*E   # convention: positif = gauche = v decroissants
    v=dbut*tan(radians(-a)); ds=dbut/cos(radians(a))
    el=el0+z2*V['tir.erreur_hauteur']*E; h=max(0,ds*tan(radians(el)))
    vol=hypot(ds,h)/vt
    portee=V['gardien_provisoire.portee']+V['gardien_provisoire.vitesse_plongeon']*max(0,vol-V['gardien_provisoire.reaction'])
    cadre=abs(v)<3.66 and h<2.44
    issue=('arret' if abs(v-0)<=portee else 'BUT') if cadre else 'non_cadre'
    print(f"   z1={z1:+} z2={z2:+} E={E}: angle {a:.3f} v={v:.3f} (y={-v:.3f}) dsol={ds:.3f} elev={el:.3f} h={h:.4f} vol={vol:.4f}s portee={portee:.4f} cadre={cadre} -> {issue}")
tir(0,0); tir(0.5,1.0); tir(0.5,1.7); tir(-0.5,1.0)
print("   S42 variante: adversaire a 2 m du tireur")
prs=1-2/V['pression.rayon']; E2=(1+V['execution.part_pression']*prs)*1*(V['execution.base_technique']-n); print("   pression",prs,"E",E2); tir(0.5,1.0,E2)

print("=== EXEMPLE 3 ===")
uc=13.125+26.25*(3-1); dec=0.6*(uc-39.375)
ref={'centraux':22,'lateraux':25,'milieux':37,'attaquants':50}; nb={'centraux':2,'lateraux':2,'milieux':4,'attaquants':2}
ph={k:v+dec for k,v in ref.items()}; print("1 uc",uc,"decalage",dec,ph)
h5={k:v+1*V['bloc.decalage_hauteur'] for k,v in ph.items()}; print("2",h5)
ubar=sum(h5[k]*nb[k] for k in h5)/10; print("3 ubar",ubar)
res={}
for cran in (1,5):
    s=(cran-3)/2; fac=1-s*V['bloc.part_compacite']
    r={k:ubar+(v-ubar)*fac for k,v in h5.items()}; res[cran]=r
    ligne=r['lateraux']  # meneur = numero 2, arriere lateral
    print(" cran",cran,"facteur",fac,{k:round(v,2) for k,v in r.items()},"ligne",round(ligne,2),"longueur",round(r['attaquants']-ligne,2),"espace",round(r['milieux']-ligne,2),"moitie",round((r['milieux']-ligne)/2,2))
v0=sqrt(V['passe.vitesse_arrivee']**2+2*V['ballon.frottement']*15); tb=(v0-12)/V['ballon.frottement']
a=V['deplacement.acceleration_plancher']+n*V['deplacement.acceleration_etendue']; m=V['deplacement.vitesse_plancher']+n*V['deplacement.vitesse_etendue']
reac=V['anticipation.reaction_max']*(1-n)
print("6 v0",round(v0,3),"temps ballon",round(tb,3),"a",a,"m",m,"seuil",m*m/(2*a),"reaction",reac)
for cran in (1,5):
    dd=(res[cran]['milieux']-res[cran]['lateraux'])/2; x=max(0,dd-V['controle.rayon'])
    dur=sqrt(2*x/a) if x<=m*m/(2*a) else m/a+(x-m*m/(2*a))/m
    print(" cran",cran,"x",round(x,3),"duree",round(dur,3),"acces",round(reac+dur,3),"liberte",round(reac+dur-tb,3))
```

### `sit.py` : S02, S18, S19, S13

```python
import sys; sys.path.insert(0,'/tmp/verif-b')
from vals import charger
from math import *
V=charger()
def b(x,a,c): return max(a,min(c,x))
def b01(x): return b(x,0,1)
def bP(x): return b(x,V['bornes.probabilite_min'],V['bornes.probabilite_max'])
def dist(a,c): return hypot(a[0]-c[0],a[1]-c[1])
def dseg(J,A,B):
    ax,ay=A;bx,by=B;jx,jy=J
    L2=(bx-ax)**2+(by-ay)**2
    t=0 if L2==0 else b(((jx-ax)*(bx-ax)+(jy-ay)*(by-ay))/L2,0,1)
    return hypot(jx-(ax+t*(bx-ax)),jy-(ay+t*(by-ay)))
BUT=(105,0); MB=(0,0)
def Val(P,but=BUT):
    d=dist(P,but); return max(V['valeur.plancher'],V['valeur.max']*max(0,1-d/V['valeur.portee'])**2)
def rot(d,a):
    a=radians(a); return (d[0]*cos(a)+d[1]*sin(a), -d[0]*sin(a)+d[1]*cos(a))
n=0.5; w=V['decision.poids_risque']
print("=== S02 (R12, pas a pas) ===")
vit=12.0; pos=0.0; pas=0; f=V['ballon.frottement']
while vit>1e-12:
    nv=vit-f*0.1
    if nv<0: pos+=vit*vit/(2*f); vit=0
    else: pos+=0.1*(vit+nv)/2; vit=nv
    pas+=1
print("arret apres",round(pos,4),"m au pas",pas,"; formule w2/2f =",12**2/(2*f))
# autres lectures (avant reprise)
for nom,fn in (("vitesse avant baisse",lambda a,c:a),("vitesse apres baisse",lambda a,c:c)):
    vit=12.0;pos=0.0
    while vit>1e-12:
        nv=max(0,vit-f*0.1); pos+=0.1*fn(vit,nv); vit=nv
    print("  lecture",nom,":",round(pos,2))
def tir_note(T,s_loin,s_role=0,pres=0,fc=0):
    dbut=dist(T,BUT)
    if dbut>V['tir.distance_max']: return None
    a1=atan2(3.66-T[1],105-T[0]); a2=atan2(-3.66-T[1],105-T[0]); th=min(abs(degrees(a1-a2)),V['tir.angle_plein'])
    k=V['tir.perte_par_metre']*(1-s_loin*V['tir.part_tirs_de_loin'])
    p=bP(V['tir.reussite_base']-k*dbut-V['tir.perte_angle']*(1-th/V['tir.angle_plein'])-V['tir.perte_pression']*pres-V['tir.perte_cone']*fc+V['tir.gain_technique']*(n-0.5))
    return th,k,p,V['tir.valeur']*p-V['tir.cout_echec']*(1-p)+s_role*V['tir.bonus_role']
def conduites(P,adv=[],pres=0,s=0):
    out=[]
    db=dist(P,BUT); u=((BUT[0]-P[0])/db,(BUT[1]-P[1])/db)
    for nom,a in (('but',0),('droite',-45),('gauche',45)):
        d=rot(u,a); D=(P[0]+5*d[0],P[1]+5*d[1])
        fD=max([b01(1-dseg(A,P,D)/V['conduite.espace_libre']) for A in adv],default=0) if adv else 0
        p=bP(1-V['conduite.perte_fermeture']*fD-V['conduite.perte_pression']*pres)
        out.append((nom,round(Val(D),4),round(p,3),round(Val(D)*p-w*(1-p)*Val(P,MB)+s*V['conduite.bonus_role'],4)))
    return out
def tempo(P,pres=0):
    p=bP(1-V['temporisation.perte_pression']*pres); return round(Val(P)*p-(1-p)*Val(P,MB),4)
def passe_sol(P,D,adv=[],pres=0,wr=None):
    d=dist(P,D); fz=max([b01(1-dseg(A,P,D)/V['passe.couloir_ouvert']) for A in adv],default=0)
    p=bP(V['passe.reussite_base']-V['passe.perte_par_metre']*d-V['passe.perte_ligne']*fz-V['passe.perte_pression']*pres)
    return round(d,2),round(fz,3),round(p,4),round(Val(D),4),round(Val(D)*p-(wr if wr is not None else w)*(1-p)*Val(D,MB),4)
def passe_lob(P,D,adv=[],pres=0):
    d=dist(P,D)
    if d<V['passe.lobee_distance_min']: return None
    fr=b01(1-min([dist(D,A) for A in adv],default=1e9)/V['passe.rayon_reception'])
    p=bP(V['passe.lobee_reussite_base']-V['passe.lobee_perte_par_metre']*d-V['passe.lobee_perte_reception']*fr-V['passe.perte_pression']*pres)
    return round(d,2),round(fr,3),round(p,4),round(Val(D)*p-w*(1-p)*Val(D,MB),4)
print("=== S18 ===")
T=(85,0)
for cran in (5,1):
    s=(cran-3)/2; th,k,p,note=tir_note(T,s)
    print("cran",cran,"theta",round(th,2),"perte angle",round(V['tir.perte_angle']*(1-th/30),4),"k",round(k,4),"p",round(p,4),"note tir",round(note,4))
print("conduites",conduites(T),"tempo",tempo(T),"bruit max",V['decision.bruit']*(1-n))
print("=== S19 ===")
P=(95,25); A9=(90,0);A10=(94,4);A11=(94,-4)
db=dist(P,BUT); B1=(105-2*(105-P[0])/db, 0+2*(P[1]-0)/db); print("gardien B1",(round(B1[0],2),round(B1[1],2)))
Z=(105-V['centre.distance_but'],0)
npart=sum(1 for X in (A9,A10,A11) if dist(X,Z)<V['centre.rayon_zone'])
for npp in (npart,2):
    p=bP(V['centre.reussite_base']+V['centre.gain_partenaire']*npp); base=Val(Z)*p-w*(1-p)*Val(Z,MB)
    print("np",npp,"p",p,"V(Z)",round(Val(Z),4),"Vadv(Z)",Val(Z,MB),"note sans bonus",round(base,4),"cran5",round(base+V['centre.bonus_role'],4),"cran1",round(base-V['centre.bonus_role'],4))
for nom,X in (('A9',A9),('A10',A10),('A11',A11)):
    print("passe sol",nom,passe_sol(P,X,[B1]),"lobee",passe_lob(P,X,[B1]))
print("conduites",conduites(P),"tempo",tempo(P))
print("tir",[round(x,4) for x in tir_note(P,0)])
print("=== S13 (controle du point signale par l'Equilibreur: non refait par lui) ===")
P=(38,0);D=(53,0);B4=(45.5,1.8); pres=max(0,1-dist(P,B4)/4)
for cran in (1,5):
    s=(cran-3)/2; wr=w*(1-s*V['decision.part_risque']); print("cran",cran,"w",wr,passe_sol(P,D,[B4],pres,wr))
print("tempo",tempo(P,pres),"conduites (curseur cran1)",conduites(P,[B4],pres,-1),"pression",pres)
```
