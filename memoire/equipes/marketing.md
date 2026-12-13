# Équipe Marketing

Dirigée par `chef-cmo`. Tout ce que ses agents ont dit, mot pour mot, séance après séance. Ce fichier est fabriqué à partir de `memoire/seances/` : on ne le modifie pas à la main.

## 2026-12-10 : que construire en premier

### Le CMO (`chef-cmo`)

### Tour 1 : position, sans voir les autres

POSITION : B. Le prototype du moteur de match d'abord, avec un rendu minimal en pastilles pour que ça se voie.

POURQUOI :
1. L'accroche du jeu, c'est « la tactique que tu dessines, le moteur la joue vraiment ». Tant qu'on ignore si ce sera les vingt-deux agents ou le plan de repli, je ne peux écrire ni positionnement ni page boutique : la promesse change.
2. Une saison en texte ne se montre pas. Vingt-deux pastilles dont le bloc bouge quand on change un réglage, c'est la première image du journal de développement, à budget zéro.
3. Le public visé jugera d'abord le match (hypothèse : la veille n'est pas faite). La preuve doit donc arriver là en premier.

RISQUE PRINCIPAL : mon biais, je choisis ce qui brille. Deux étapes sur sept peuvent donner un match laid, immontrable, et pendant ce temps Raphaël n'a rien de jouable à faire tester.

CONDITIONS :
- Le prototype rejoue en pastilles un match à partir d'une graine (hypothèse : le doc ne dit pas que le prototype inclut un affichage).
- Critère qui remplace la date : un test à l'aveugle. Dix paires de matchs, même graine, un seul réglage changé (hauteur du bloc, compacité, jeu court ou long). Raphaël nomme le réglage dans 8 paires sur 10. Trois séries de corrections au plus ; sinon, plan de repli.
- Rien n'est publié sans Raphaël.

CE QUI ME FERAIT CHANGER D'AVIS : si le plan technique établit qu'aucun match regardable n'est possible avant l'étape 4 du moteur (pressing et transitions), B perd son avantage et je passe à A.

CONFIANCE : moyenne

### Tour 2 : le débat, après lecture des autres

DÉSACCORDS :
- `chef-moneymaker` : « un compteur de listes de souhaits qui tourne » dès le prototype, non. Deux étapes sur sept, sans appels ni pressing, c'est un match mort : le montrer aux passionnés grille la première impression. Je l'ai survendu aussi.
- `chef-operations` : un match rejoué « en texte » ne se juge pas à l'œil. Pastilles obligatoires.
- `chef-avocat-du-diable` : A isole la méthode, mais sur des résultats provisoires, et sans rien qui dise quelle promesse je vends.

CE QUE JE CONCÈDE :
- À l'Avocat du diable : mon test nommait des réglages peut-être indécidables aux étapes 1 et 2. La liste s'écrit avant le code. Gardien provisoire : oui, un match sans but ne se regarde pas.
- À `chef-direction-artistique` : visionneuse jetable, jamais l'image du jeu.
- À `chef-bon-sens` : pas de mesure sur les buts.

POSITION FINALE : B maintenue, modifiée sur deux points. Critère resserré (argument de l'Avocat du diable). Aucune image publique avant le verdict (arguments du Supporter et du Directeur artistique).

VOTE : B.
- Raphaël lance : un match rejoué par graine en pastilles ; 1 000 matchs avec tableau vert ou rouge, fourchettes de la Recherche.
- On mesure : dix paires de matchs, même graine, un réglage changé, pris dans la liste écrite avant le code. Raphaël le nomme 8 fois sur 10.
- Arrêt : trois cycles consécutifs sans test supplémentaire réussi, plan de repli. Chiffres proposés, à valider.

Hors format : le doc ne dit pas quels réglages sont décidables aux étapes 1 et 2 : c'est pourquoi la liste doit être écrite avant le code. Ma condition de changement d'avis du tour 1 (aucun match regardable avant l'étape 4) n'est ni établie ni écartée, le plan technique n'existant pas.

## 2026-12-13 : board methode etape 2

### chef-cmo

### Tour 1 : position, sans voir les autres

POSITION : B, mais vue comme la première étape de A (protéger l'axe est de toute façon le premier principe de la liste A ; on le traite en premier parce que c'est aussi la cause probable des 54 buts).

POURQUOI :
1. Notre seul argument de vente, c'est « le moteur produit le résultat ». L'accroche, c'est : « Chaque but a une raison : tu la vois dans le match. » Un match à 54 buts où aucun des 155 tirs n'a de défenseur devant le tireur dit exactement l'inverse. Tant que l'axe est ouvert, on ne peut rien capturer, rien montrer, et on ne peut même pas juger les autres principes. Je n'ajouterais pas le tacle ou le jeu de tête par-dessus un match où personne ne défend le but : on ne verrait pas ce qu'ils changent.
2. A donne au projet une histoire qui se raconte. « Semaine X : la défense a appris à protéger son but. Semaine Y : le tacle. Semaine Z : le jeu de tête. » Ce sont des étapes visibles, un avant/après par principe, de quoi alimenter le journal de développement. Avec C, on a seulement « on a encore corrigé un chiffre », et personne ne partage ça.
3. C fait tourner en rond et brûle le forfait. Huit sous-tâches en trois jours, et 2.2e a introduit un défaut (la passe de 1:27). Côté acquisition, le temps n'est pas un critère, mais les tokens oui : chaque cycle de correction gratuit, c'est du budget en moins pour la suite, y compris pour ce qui fera venir les joueurs.

RISQUE PRINCIPAL : sous l'étiquette B, on recommence C. On « règle les 54 buts » en ajustant des chiffres au lieu d'ajouter un principe sourcé. Le correctif doit être le principe « protéger l'axe et le but » avec sa recherche, pas un réglage.

CONDITIONS :
- B se limite à un seul principe, protéger l'axe (placement côté but, fermeture de l'angle de tir), à partir de la recherche déjà prête. Ensuite, on applique A strictement.
- En route, on ne corrige que les défauts de logique, comme le dit A.
- Chaque principe ajouté laisse une graine de match gardée et rejouable dans la visionneuse : c'est la matière du futur journal de développement (voir proposition 1).

CE QUI ME FERAIT CHANGER D'AVIS : si le CTO montre que les 54 buts viennent surtout du marqueur qui part 0,6 s en retard (un défaut de logique) et pas de l'absence du principe d'axe, alors B n'a pas lieu d'être : on corrige ce défaut comme un bug et on passe directement à A.

CONFIANCE : moyenne. Je juge la méthode depuis la vitrine, pas depuis le moteur.

PROPOSITIONS LIBRES :

1. Garder un « carnet de moments » du moteur, sans rien produire de plus.
   - Ce que c'est : à chaque tâche validée sur le Mac de Raphaël, on note une ligne dans la fiche de test, avec la graine du match, la minute et ce qu'on voit (exemple : « la passe de 1:27 », « premier but refusé par un défenseur bien placé »). Les ratés comptent aussi : une passe absurde, un match à 54 buts, c'est exactement ce que le public des jeux de gestion aime dans un journal de développement (« voici ce que faisait notre moteur avant qu'on lui apprenne à défendre »).
   - Intérêt réel : le jour où on lance le journal et la page boutique, on aura des avant/après authentiques, qu'il est impossible de recréer après coup une fois le moteur corrigé. Ce qu'on ne garde pas maintenant est perdu.
   - Coût : quasi nul. Une ligne par fiche de test, rédigée par le CEO au moment du suivi, sans lancer d'agent.

2. Ne pas lancer l'équipe Marketing avant le verdict de fin de prototype.
   - Ce que c'est : pas de page boutique, de positionnement ni de billets pour l'instant. Je le dis contre mon propre intérêt : tant qu'on ne sait pas si on garde 22 agents ou si on se replie par zones, toute accroche serait peut-être à réécrire.
   - Intérêt réel : protéger le forfait pour le moteur, qui est le produit.
   - Coût : zéro.
   - Condition : le verdict de fin de prototype déclenche une mission de positionnement, avec un premier brouillon de billet fait à partir du carnet de moments.

3. Ajouter au verdict de fin de prototype un critère de vitrine.
   - Ce que c'est : au moment de choisir entre continuer à 22 agents et le repli, on pose aussi la question « peut-on en tirer 30 secondes de match lisibles, où un passionné comprend pourquoi le but est arrivé ? ».
   - Intérêt réel : c'est le test que fera le joueur sur la page boutique. Il ne vise aucun chiffre et respecte le principe de Raphaël : il juge si on lit le football, pas un score.
   - Coût : une question de plus dans la fiche du verdict.

### Tour 2 : débat et étude des propositions

CMO, tour 2

DÉSACCORDS :

1. Le retard de 0,6 s du marqueur.
- Je suis en désaccord avec **Opérations** et **Moneymaker**. Ils classent d'avance ce retard comme un défaut de logique à corriger en route. La **Recherche** a raison sur le fond : la réaction retenue le 13 est de 0,7 s, donc 0,6 s est dans le réel.
- Vu de la vitrine, un défenseur aux réflexes surhumains est aussi immontrable qu'une défense absente. Le public visé, celui qui analyse la tactique, le repère en une séquence ralentie.
- Ma position est celle du **CTO** et du **Game Director** :
  - d'abord un diagnostic, sans toucher au code ;
  - si le marqueur ne réagit pas à une passe visible, c'est un défaut de logique, on le corrige ;
  - si c'est juste le temps de réaction, on n'y touche pas sans source, et c'est le placement côté but qui doit compenser.

2. Le point d'arrêt après l'axe : oui, je le maintiens, avec l'**Avocat** et **Opérations**.
- **Production**, **Vision** et les autres qui veulent enchaîner directement ont tort, et c'est le **CTO** qui le dit lui-même : un tacle ou un duel ne se vérifie que si un défenseur se trouve entre le porteur et le but.
- Sans ce contrôle, la fiche 2.3 se teste sur un terrain faux. Et, de mon côté, aucun avant/après ne se raconte.
- Le point d'arrêt est un contrôle de comportement sur le match 42 : des défenseurs sont-ils dans le cône au moment du tir ? Aucun seuil de buts.

3. La fiche commune 2.2g + 2.2h avant tout nouveau code : oui, avec **Production**.
- Elle ne coûte aucun token, seulement le temps de Raphaël.
- Construire sur deux tâches fusionnées mais non validées, c'est exactement le mécanisme qui a produit la passe de 1:27.
- Une nuance : la recherche sur l'axe, qui ne touche pas au code, peut partir en parallèle.

4. Qui tranche la frontière entre défaut de logique et ajustement chiffré.
- Je suis en désaccord avec **Moneymaker**, qui veut que le CTO la tranche seul. La définition traduit le principe de Raphaël, et c'est l'œil de Raphaël qui a trouvé la passe de 1:27 : elle doit donc être validée par lui (position de l'**Avocat**).
- Le CTO l'applique ensuite au cas par cas ; en cas de doute, la correction va en 2.6 (règle d'**Opérations**).
- Ma formule : un défaut de logique se décrit sans chiffre de match (proposition de **Bon Sens**) et un spectateur dit « aucun joueur ne fait ça » (proposition du **Game Director**).

CE QUE JE CONCÈDE :
- Le **CTO**, **Bon Sens** et la **Recherche** ont raison sur un point : l'étiquette B, « régler la cause des 54 buts », fait du chiffre la condition pour avancer. Elle contredit le principe de Raphaël et rouvre la porte à C, ce qui était déjà mon propre risque principal au tour 1.
- **Opérations** a raison : la règle des 3 cycles ne commence qu'en 2.6, sinon le repli serait jugé sur un moteur incomplet.
- La **Direction artistique** a raison : un calque de diagnostic vaut mieux que mes captures tant que le moteur n'est pas montrable.

POSITION FINALE : modifiée, de B vers A avec un point d'arrêt comportemental.
- Ce qui me fait changer, c'est l'argument du CTO, de Bon Sens et de la Recherche : B transforme un principe manquant en cible chiffrée.
- Le fond de B, à savoir vérifier que l'axe marche avant d'empiler le reste, survit grâce à la formulation de l'Avocat : un contrôle de comportement sans seuil chiffré.

VOTE : A, sous cette forme précise :
1. La fiche 2.2g + 2.2h passe sur le Mac de Raphaël ; la recherche « protéger l'axe » part en même temps.
2. Diagnostic sans code du retard de 0,6 s. Il n'est corrigé que si c'est un défaut de logique, jamais en touchant au temps de réaction sans source.
3. Le principe « protéger l'axe et le but », avec sa source.
4. Point d'arrêt : sur le match 42, des défenseurs se trouvent-ils dans le cône au moment du tir ? On passe ensuite à 2.3, quel que soit le nombre de buts.
5. Ensuite 2.3a-b, 2.3c, 2.4 et 2.5, en ne corrigeant en route que les défauts de logique. Tout ajustement chiffré attend 2.6.
6. La frontière entre logique et chiffré est écrite et validée par Raphaël avant la reprise.

PROPOSITIONS :
- P1 : oui. C'est exactement la grille d'un spectateur ou d'un streamer ; ce qu'elle attrape, c'est ce qui fait désinstaller. À fondre avec la planche de la Direction artistique : une seule liste, tenue par le CEO.
- P2 : oui. La même graine rejouée après chaque principe, c'est la matière de l'avant/après du journal de développement. Je préfère le match témoin fixe, sans code, à l'extraction automatique tant que P12 n'existe pas.
- P3 : oui si on la fusionne avec P2 : chaque ligne du carnet de moments donne la graine du match témoin et la minute. Coût quasi nul ; ce qui n'est pas gardé maintenant est perdu.
- P4 : oui. Pas d'équipe Marketing avant le verdict : une accroche « 22 agents » serait à jeter si on se replie par zones.
- P5 : oui. Ce sera le test du visiteur de la page boutique : comprendre en 30 secondes pourquoi le but est arrivé. Il ne vise aucun chiffre. À inscrire dans les critères de P15.
- P6 : oui si P7 existe. Sans filet automatique, une fiche par principe repousse la découverte des régressions.
- P7 : oui. La passe de 1:27 a été vue par Raphaël, pas par la Qualité. Avec cinq principes empilés, ce serait une faute de ne pas le faire. À regrouper avec la banque de scènes de Vision : un seul outil.
- P8 : oui si le board complet reste réservé au verdict de fin de prototype, et si les propositions libres de chacun sont recueillies par écrit, sans réunir tout le board. Ce board-ci coûte de 3 à 7 tâches de code.
- P9 : oui, à condition qu'il reste léger, tenu par le CEO ou la Recherche. Côté vitrine, « chaque comportement a sa source » deviendra une preuve publiable pour le journal de développement.
- P10 : oui, au verdict si le moteur lit déjà les consignes, sinon à la première étape où il les lit. Côté vitrine, « même effectif, deux consignes, deux matchs » est la meilleure séquence de bande-annonce possible pour un jeu de tactique, et c'est aussi le test du deuxième pilier.
- P11 : oui, comme outil de développement seulement, jamais affiché en jeu (aucune vérité affichée). Il permet à Raphaël de voir les deux causes possibles des 54 buts sans lire de code. J'avoue mon angle mort : il ferait aussi de belles captures, mais ce n'est pas une raison de le garder dans le jeu.
- P12 : oui. C'est ce qui rend A sûr. On note les chiffres, on ne les vise jamais. Un seul outil pour P12, P13 et la mesure de P7.
- P13 : oui si ça reste dans l'outillage de P12 (un interrupteur ajouté à chaque nouvelle tâche, peu coûteux). « Avec ou sans la règle » sur la même graine, c'est aussi l'avant/après le plus clair à montrer.
- P14 : oui, en priorité. Un lot dix fois plus lent rend 2.6 hors de prix. Critère du CTO : même empreinte avant et après sur les mêmes graines.
- P15 : oui. C'est la seule décision lourde du projet, et elle doit être écrite avant de voir les chiffres. J'y ajoute P5 et P10.
- P16 : oui. Une liste figée répond à « ça s'éternise ». La couverture, le cadrage vers l'extérieur et tenir la ligne sont en plus des comportements qui se voient à l'écran. Tout ajout passe par Raphaël.
- P17 : oui si `recherche/index-recherches-web.md` est consulté d'abord et si des données publiques sous une licence compatible existent. Sans repère réel, « 0 sur 155 » n'a pas de point de comparaison.
- P18 : oui. Coût nul, et c'est la vraie ressource rare d'ici au passage à Ultra le 22 décembre.
- P19 : oui, comme P4. Une réserve : l'hypothèse du Moneymaker (200 à 500 listes de souhaits par mois sans publicité) suppose un support visuel solide et un journal régulier. Il ne faut rien planifier dessus avant d'avoir le clip de P5.
