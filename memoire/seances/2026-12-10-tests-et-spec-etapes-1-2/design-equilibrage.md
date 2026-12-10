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
