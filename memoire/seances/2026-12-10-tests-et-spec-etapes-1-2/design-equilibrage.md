# design-equilibrage

FAIT : la liste des tests décidables des étapes 1 et 2 est écrite : 22 tests décidables (17 indicateurs ou effets distincts), un 23e non décidable en l'état, une fiche par test, le tableau récapitulatif, les conventions de méthode, les manques, les écartés. Aucune simulation lancée, aucun chiffre inventé.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-equilibrage.md

COMMENT VÉRIFIER : lire le livrable. Le compte par classe : établis 5 (4 indicateurs), fragiles 2, sens sourcé 8 (5 effets), sens sans source 3, exécution 4, puis le tableau par réponse de Raphaël. Les sept fourchettes sont celles de la fiche statistiques, section 5, toutes « Établi ». Rien n'est lançable.

À VALIDER PAR RAPHAËL :
- La lecture du compte. En repères chiffrés établis, hors fragiles : 5 tests sur 4 indicateurs (dont les fautes, comparaison affaiblie), 4 sur 3 sans les fautes, 2 si Q6 n'est pas validée. C'est sous cinq, sauf en ajoutant les fragiles ou les tests de sens.
- Dix conventions de méthode, dont : 1 000 matchs ; sens jugé sur dix paquets de cent, dix sur dix ; aucune taille d'effet exigée ; tests chiffrés comptés à partir de l'étape 2 (à l'étape 1, un ballon tenu ne peut pas être pris, règle R61) ; tirs cadrés jamais « progrès » à eux seuls.
- Fautes, trois tests sans source, écart-type des tirs et effet C3 (écartés par moi) : garder ou non.

CE QUI RESTE :
- Les deux remarques de `design-tactique`, confirmées à la main. Tirs cadrés : le test reste, fragile, avec trois réserves. Conduite : une passe de 15 mètres ne bat la conduite que si elle gagne 12 mètres. Aucune fourchette ne bouge ; passes par match et tirs pour 100 passes risquent le rouge au premier lot : valeurs à régler pendant les cycles.
- Manques de la spécification, pour `design-technique` : définition de la ligne du milieu ; membres de la ligne défensive dans l'en-tête ; issue `sans_suite` du `tir`, citée mais absente du tableau ; équipe du `duel` ; gardien absent de l'en-tête. Les demandes 1 et 3 à la Technique (`equipe`, `trame`) conditionnent presque tout.
- Outil : huit besoins pour les tests à deux scénarios ; quinze scénarios, 15 000 matchs par lot, durée inconnue.
- L'étape 2 n'ajoute aucun test établi sans réserve. En cas de repli : 14 tests intacts, 2 dégradés, 6 perdus.
- `seuils.md` non créé. Mémoire : non consultée.

## Reprise après relecture

FAIT : reprise unique de la liste des tests, ajustée à la spécification reprise. Compte : 22 tests avant, 23 après (établis 5 et 5, fragiles 2 et 2, sens sourcé 8 et 9, sens sans source 3 et 3, exécution 4 et 4). `SOU-C4a` entre, sous deux conditions. Aucune fourchette, aucun sens, aucune classe ne bouge ; aucune simulation.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-equilibrage.md

COMMENT VÉRIFIER : lire la section finale « Ce qui a changé à la reprise » (21 lignes), puis « Le compte ». Tableau récapitulatif : 5 `ETA`, 2 `FRA`, 9 `SOU`, 3 `NSO`, 4 `EXE`. Le mot `type` n'est plus dans aucune formule.

À VALIDER PAR RAPHAËL :
- La lecture du compte : inchangée en repères chiffrés (sous cinq, selon la lecture).
- « Entre les lignes » dans `SOU-C4a` : entre les hauteurs moyennes des deux lignes (ma définition, sans chiffre).
- Le poids de `SOU-C4a` : la consigne raccourcit la bande où l'on compte ; une part de l'écart est acquise par construction.
- Points 20, 21, 22 et règle R57 de la spécification : effets dans le tableau des réponses.
- Borne de la passe longue : la relance « longue » de S14 mesure 31,4 m, sous les 32 m.

CE QUI RESTE :
- Cinq des 23 tests attendent la Technique : `SOU-C4a` (demande 12), les quatre `EXE` (demande 13). Sans elles : 18.
- Mes choix : « passe réussie » ne lit pas `controle` (rien ne change en cas de repli ; écart vers le haut au plus, taille inconnue) ; un tir `sans_suite` compte comme un tir, sauf dans `FRA1`.
- Contrôlé dans les règles : pas de duel aérien sous 32 m (refait : 32,1) ; 31,4 m en S14 (refait) ; S13 non refait. Premier lot : `NSO-C8` risque le rouge, `SOU-C6a` et `SOU-C4b` incertains.
- Signalé, non touché : R74 met le gardien provisoire « hors des tests », alors que ses passes comptent et que le point 22 s'appuie dessus ; `gardien` a deux formes (en-tête, joueur) ; en cas de repli, 7 tests perdus au lieu de 6.
- `specs/modele-de-donnees.md` non touché. Mémoire : non consultée.

## Retouche après le contrôle de la Qualité

FAIT : fiche `EXE-F3` corrigée : mesure sourcée (sources minces), sens non sourcé, tenant à la définition du réglage ; le sens sourcé de F3 est la moitié écartée. Classe inchangée : ni tableau ni compte touchés.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/equilibrage/01-tests-decidables-etapes-1-2.md (lignes 517, 518 ; note de retouche en fin de fichier)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-equilibrage.md

COMMENT VÉRIFIER : lire la fiche `EXE-F3`, puis la fiche tactique, F3, ligne « Sens ».

À VALIDER PAR RAPHAËL : rien de nouveau.

CE QUI RESTE :
- Comptes Qualité : la tête dit 23, 18, sept, quatre sur trois, deux. Aucun nombre ne diffère ; « trois peu parlants » n'y est pas écrit : mêmes tests écartés comme « fragiles » et « sans les fautes ».
- `SOU-C1` cite encore R74 : à relire après sa retouche.
