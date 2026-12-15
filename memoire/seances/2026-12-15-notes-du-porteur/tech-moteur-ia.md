# Notes du porteur écrites à part, hors du journal (Développeur IA de match)

## Tour 1

FAIT : à chaque décision du porteur, le moteur remet maintenant à un observateur les notes de chaque option évaluée et le choix final. `./simu match --graine N --notes-du-porteur` les écrit dans `sorties/matchs/match-N.decisions.jsonl`, hors du journal haché. Aucune règle ni aucun comportement n'a changé : empreintes identiques avec et sans l'option. La section 5 du script de mesure relit ce fichier.

FICHIERS :
- `jeu/src/Match.Agents.Decision/NotesDuPorteur.cs` (nouveau) : les fiches `DecisionNotee` et `OptionNotee`, l'observateur `ObservateurDesNotes`, et `Decider` (évaluer, puis choisir, puis appliquer le repli de R50 ou R71, puis noter si un observateur est là).
- `jeu/src/Match.Agents.Decision/LePorteurDecide.cs` : les quatre appels `Choisir(Evaluer(…))` passent par `Decider`. `Evaluer` reçoit une liste facultative de détails : la note avant le bruit de R48, f et pr_X de R37, fr de R38, fd de R44, fc de R40. `Meilleure` est sortie de `Choisir`, sans changer sa logique.
- `jeu/src/Match.Agents/MoteurAgents.cs` : la propriété `NotesDuPorteur` est passée à la vraie Décision, pour un match comme pour une situation.
- `jeu/src/Commande/NotesDuPorteurEnFichier.cs` (nouveau) : écrit le fichier (une ligne d'en-tête, une ligne par décision, une ligne de fin avec l'empreinte du journal).
- `jeu/src/Commande/Commandes/CommandeMatch.cs` : l'option `--notes-du-porteur`. Avec le moteur factice, elle est refusée par un message en français.
- `jeu/src/Commande/Commandes/CommandeAide.cs` : une ligne pour l'option.
- `jeu/tests/Match.Agents/TestsDesNotesDuPorteur.cs` (nouveau) : deux classes, 12 tests.
- `jeu/outils/mesure_evitement_duel.py` : la section 5 et l'option `--notes-seulement`.
- `jeu/LISEZMOI.md` : la section « Les notes du porteur », l'option ajoutée dans « Les options », et le nombre de tests passé à 1505.

EMPREINTES (Linux, relevées après le code) :
- `./simu match --graine 42` : `a31f.2919.28da` sans l'option comme avec, 4213 décisions notées.
- `./simu match --graine 18` : `e392.8343.3336` sans l'option comme avec, 4125 décisions notées.
- Le fichier de notes pèse environ 11 Mo par match.

TESTS : `./simu verifier` donne `RÉSULTAT : TOUS LES TESTS PASSENT (1505 sur 1505).`, soit 1492 + 13 : mes 12 tests, plus un cas ajouté d'office par le test des interdits, qui lit le nouveau fichier source. Les nouveaux tests :
- empreinte de la graine 42 avec et sans observateur, au niveau du moteur ;
- graine 18 par la commande elle-même : sans l'option, `e392.8343.3336` et aucun fichier de notes ; avec, la même empreinte ;
- format du fichier : en-tête, champs et leur ordre, décisions dans l'ordre du match, ligne de fin égale à l'empreinte du journal ;
- l'observateur ne change pas l'empreinte de `s41`, `s20-adversaire`, `s14-longue` et `s40` ;
- « un porteur décide » : dans `s41`, le 7 choisit la passe au 10, qui a la plus haute note et que le journal montre au même pas ; dans `s20-adversaire`, il choisit le dribble, et le duel du journal vise le même adversaire au même pas ; dans `s40`, il attend ;
- graine 42 : chaque choix est la plus haute note (R49), et chacune des passes choisies (plus de 1000) se retrouve dans le journal : même pas, même partenaire, même trajectoire, même point visé ;
- symétrie des équipes, graine 42 : A et B ont plus de 500 décisions dans chaque période. Pour les deux équipes, la position du porteur et sa distance à l'adversaire le plus proche sont celles de la trame lue, et la longueur de chaque option est la distance du porteur à son point ;
- le moteur factice refuse l'option, et l'exemple du message marche.

CHIFFRES RELEVÉS (`python3 -I outils/mesure_evitement_duel.py --notes-seulement 42 18`, 2 matchs) :
- 8061 décisions en jeu (remises et gardien exclus). Dans 2591 d'entre elles (32,1 %), un adversaire est à moins de 3 m du porteur ; cette distance est lue sur la photo de la décision, gardien compris.
- Note moyenne de la meilleure option de chaque famille sous un défenseur à moins de 3 m. C'est la note comparée, bruit compris ; entre parenthèses, la note sans bruit.

| Option | Évaluée dans | Note moyenne | p moyen | Choisie |
|---|---|---|---|---|
| Passe | 100 % des décisions | +0,0877 (+0,0873) | 0,716 | 73,2 % |
| Dribble | 16,5 % | +0,0353 (+0,0352) | 0,450 | 1,4 % |
| Conduite | 100 % | +0,0610 (+0,0597) | 0,531 | 15,3 % |
| Attente | 100 % | +0,0419 (+0,0417) | 0,483 | 0,4 % |

  Pour mémoire, le tir est évalué dans 52,7 % des cas (choisi 4,9 %) et le dégagement dans 4,9 % (choisi 4,9 %).
- Quand la passe et le dribble sont tous deux évalués (427 décisions), la meilleure passe devance le dribble dans 89,9 % des cas, avec un écart moyen de +0,0345.
- Dribble à la meilleure note mais passe choisie : 0 sur 2591 (0,00 %). C'est le résultat attendu : le choix est toujours au maximum.
- Croisement avec le journal : le dribble a la meilleure note dans 35 décisions, et une passe a été jouée à ce pas par ce porteur dans 0 d'entre elles.
- Les 1805 passes au sol choisies sous pression :
  - la ligne y est lue tout à fait ouverte (f = 0) dans 98,2 % des cas ; f moyen 0,009 ;
  - pr_X moyen 0,197 ; receveur à 4,56 m de son adversaire le plus proche ;
  - le porteur en attend p = 0,731, alors que le journal en montre 89,1 % reçues quand la ligne est lue ouverte (9,0 % interceptées, 1,8 % contrées) ; quand elle est lue gênée (33 passes), 48,5 % sont reçues ;
  - par décision sous pression, il a en moyenne 3,97 passes au sol à ligne lue ouverte, et aucune dans 3,6 % des cas.

Lecture prudente, à confirmer par `qualite-simulation` et `design-equilibrage` :
- Le porteur ne surestime pas la passe sous pression : il en attend 73 % de réussite, il en obtient 89 %.
- Les lignes qu'il juge ouvertes le sont vraiment dans les faits. Cela penche vers (b), une défense qui ne ferme pas les lignes, plutôt que vers (a), un passeur trop optimiste.
- S'ajoute une raison de structure : le dribble n'est proposé que si un adversaire est à moins de 2 m (`dribble.distance`) et devant lui. Il l'est donc dans 16,5 % des décisions sous 3 m (37,5 % sous 2 m), et, quand il l'est, sa note (p 0,45) est bien en dessous de celle de la passe.

COMMENT VÉRIFIER :
```
Commande à copier : ./simu match --graine 42 --notes-du-porteur
Ce que tu dois voir : `Empreinte : a31f.2919.28da` (comme sans l'option), puis
  `Notes du porteur écrites dans : sorties/matchs/match-42.decisions.jsonl (4213 décisions ; hors du journal, l'empreinte est la même que sans l'option).`
Puis : ./simu match --graine 18 --notes-du-porteur  →  `Empreinte : e392.8343.3336`, 4125 décisions.
Puis : python3 -I outils/mesure_evitement_duel.py --notes-seulement 42 18  →  la section 5 ci-dessus, avec
  `Dribble à la meilleure note mais passe choisie (fichier) : 0 sur 2591 …`.
Commande pour rejouer le match de la graine 42 : ./simu rejouer --graine 42
Minute à regarder : 00:00 (pas 1).
Ce qu'on doit voir : la première passe, du 7 bleu vers le 11. C'est la première ligne `decision` du fichier de notes
  (`"cas":"remise","choix":"passe_sol","choix_cible":11`).
Si tu vois autre chose : copie le message et donne-le au CEO.
```

À VALIDER PAR RAPHAËL : rien sur les règles du jeu, puisque l'outil ne change aucun comportement. Trois choix d'outillage, pris faute de texte qui les tranche :
- les notes sont écrites dans un fichier à part, jamais dans le journal ;
- la distance « défenseur le plus proche » compte le gardien ;
- l'option n'existe que pour `match`, pas pour `situation`.

DOUTES ET SIGNAUX (hors de ma spécialité, rien touché) :
- À `qualite-simulation` : le rapport du 2026-12-15 comptait l'attente à 33 % des décisions sous pression. D'après les notes, le porteur ne choisit d'attendre que dans 0,4 % de ses vraies décisions sous pression. L'ancien compte lisait le geste `TEMPORISER` de la trame : il inclut l'attente imposée pendant `controle.delai` (R31) et la poursuite entre deux décisions. Ce n'étaient pas des choix. Sur la graine 42, je compte 193 décisions d'attendre sur 4213, contre environ 1760 « débuts de temporisation » par match dans le rapport.
- À `design-equilibrage` : la réussite que le porteur attend d'une passe sous pression (0,73) est nettement sous la réussite réelle du moteur (0,89).
- À `design-equilibrage` : le dribble n'est offert que si l'adversaire est à moins de 2 m et devant.
- À `design-equilibrage` : quand le dégagement est offert (127 décisions sur les deux graines), il est choisi 126 fois. Sa note fixe de 0,02 passe presque toujours devant les autres options dans ces cas.
- Mes chiffres ne viennent que de 2 matchs : les ordres de grandeur tiennent, les décimales non. Pour les 12 graines du rapport, relancer `./simu match --graine N --notes-du-porteur` pour chacune, puis le script.
- Pour `tech-architecte` : le format `notes-du-porteur` (version 1) n'est pas décrit dans `specs/modele-de-donnees.md`. Il est documenté dans le LISEZMOI et en tête de `NotesDuPorteurEnFichier.cs`. À reporter s'il doit durer.
- Les tests ajoutent environ 1 min 40 s de calcul (cinq matchs complets, répartis sur deux classes qui tournent en parallèle). `./simu verifier` a pris 2 min 41 s en tout sur cette machine.

CE QUI RESTE : la mesure sur les 12 graines (seulement 42 et 18 demandées). L'option n'est pas branchée sur `situation` ni sur `rejouer`, ce n'était pas demandé. Ni commit ni poussée, comme demandé. Les journaux et les fichiers de notes des graines 42 et 18 restent dans `jeu/sorties/matchs/`.
