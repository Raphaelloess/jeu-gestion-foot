# chef-cto : relecture technique des notes du porteur

## Tour 1

RELECTURE TECHNIQUE (chef-cto) : notes du porteur, 2026-12-15

VERDICT : ACCEPTÉ AVEC RÉSERVES. Aucune réserve n'empêche d'utiliser l'outil ni de garder le code. Trois petites retouches sont à prévoir à la prochaine tâche qui touchera ces fichiers.

Limite de ma relecture : je n'avais pas d'outil pour lancer des commandes dans cette session. Je n'ai donc pas pu faire de `git diff` ni relancer `./simu verifier`. J'ai relu les fichiers dans leur état actuel : NotesDuPorteur.cs, NotesDuPorteurEnFichier.cs, la partie de LePorteurDecide.cs qui va de `GesteDuPorteur` à `Meilleure`, CommandeMatch.cs, les endroits où MoteurAgents.cs pose l'observateur, et les tests. Je compare ce code à la version d'avant telle que le rapport la décrit, pas au diff lui-même. Les empreintes aussi viennent du rapport ; les tests les vérifient.

(1) La décision du porteur est-elle strictement inchangée ? Oui.
- Ordre des tirages : seule `Evaluer` tire au sort. Dans `Ajouter`, le détail de chaque option est enregistré avant le bruit, sans aucun tirage, puis viennent les deux tirages Ua et Ub de R48, une option après l'autre, comme avant. f, pr_X, fr, fd et fc étaient déjà calculés ; ils sont seulement transmis, et aucun calcul ne s'ajoute.
- Bruit de R48 : la note sans bruit est copiée avant qu'on modifie `note`. La note comparée garde la même formule.
- Repli de R50 et R71 : `Decider` choisit d'abord avec `Choisir`. Il n'appelle le repli que si `Choisir` ne rend rien, et `Choisir` ne rend rien que si la liste des options est vide. C'est le comportement de l'ancien enchaînement « choix, sinon repli ». Les deux replis ne tirent rien au sort : `PasseAuPlusProche(s, photo)` et `Degager(s)` n'utilisent pas le flux de hasard.
- Sortie de `Meilleure` : la logique ne change pas. C'est une comparaison stricte, donc en cas d'égalité la première option dans l'ordre de R32 gagne. Le test « le choix est le maximum » applique la même règle d'égalité.
- Preuve : les empreintes sont les mêmes avec et sans l'option sur les graines 42 et 18, et sur 4 situations (s41, s20-adversaire, s14-longue, s40). Pour un changement qui se veut neutre, c'est la bonne preuve.

(2) L'observateur a-t-il un effet de bord ou un coût sans l'option ? Aucun effet de bord. Coût quasi nul.
- `Noter`, `PlusProcheAdversaire`, `PartenaireDuGeste` et `Meilleure` se contentent de lire la scène et le geste, sans rien modifier. L'observateur est fixé une fois, à la création de la Décision, et ne change plus pendant le match.
- Sans l'option : la liste de détails n'existe pas. `details?.Add(new DetailDOption(...))` ne fabrique rien et ne calcule rien quand cette liste est absente.
- Coût résiduel, négligeable : sur une remise et sur la relance du gardien, `Decider` reçoit un petit bloc de code à appeler plus tard (`() => PasseAuPlusProche(s, photo)`, `() => Degager(s)`). Comme ce bloc réutilise des données de `GesteDuPorteur`, C# fabrique très probablement un petit objet à chaque appel de `GesteDuPorteur`, donc à chaque pas où un joueur tient le ballon, y compris sans l'option. Cela fait quelques dizaines de milliers de petits objets par match, ce qui ne se mesure pas à notre échelle. À signaler à `tech-performance` seulement si une mesure le fait ressortir un jour.
- CommandeMatch : le refus avec le moteur factice a lieu avant la création du fichier. Le bloc `finally` retire l'observateur et ferme le fichier, donc un moteur réutilisé ne garde pas d'observateur.

(3) Un fichier à part d'environ 11 Mo, hors du journal haché : est-ce le bon choix ? Oui.
- Hors du journal : c'est la seule option compatible avec « l'empreinte ne bouge pas ». Le journal reste la référence, et l'outil reste un instrument de mesure. Le dossier `sorties/` est exclu du dépôt git, donc il n'y a aucun risque de l'alourdir.
- Une ligne JSON par décision : chaque ligne se lit seule, en continu, par le script Python. C'est le même choix que pour le journal.
- La version de format 1 dans l'en-tête est nécessaire : ce format évoluera, voir la réserve b.
- La ligne de fin avec l'empreinte est le bon choix, pour deux raisons. Elle relie les notes à leur journal. Et un fichier sans ligne de fin signale que le match a été interrompu : en cas d'erreur, le `finally` ferme le fichier sans appeler `Terminer`. Le script de mesure devrait refuser un fichier sans ligne de fin ; je n'ai pas vérifié qu'il le fait.
- 11 Mo par match : c'est acceptable pour 2 à 12 graines (environ 130 Mo), mais pas pour 1000 matchs (11 Go). L'option doit donc rester hors du mode lot (point 4).
- Écriture des nombres : un seul format pour tous les systèmes. Le zéro est écrit sans signe moins, et une valeur non numérique est écrite null : c'est propre.

(4) Les trois choix d'outillage
- Fichier à part : validé, voir (3).
- Gardien compté dans la distance : acceptable pour un outil de mesure, mais il crée une incohérence à corriger dans la version 2 du format (réserve a). La pression de R35, la conduite de R44 et le dribble de R47 ne comptent que les adversaires de champ. `adv_proche_m` compte aussi le gardien. Résultat : l'analyse « sous 3 m » contient des décisions dans la surface où le seul adversaire proche est le gardien. Dans ces cas, le dribble ne peut pas être proposé et la pression ne bouge pas. Le chiffre « dribble proposé dans 16,5 % des décisions sous 3 m » est donc un peu trop bas. L'ordre de grandeur tient, mais `qualite-simulation` doit le savoir.
- Option seulement pour `match` : validé. Les situations sont déjà couvertes par les tests, qui posent l'observateur directement sur le moteur. `rejouer` relit un journal et ne relance pas la décision. Le lot exclu protège le disque.

(5) Les tests suffisent-ils ? Oui pour l'essentiel, avec deux trous.
- Bien couvert : les empreintes avec et sans l'option (moteur et commande) ; le fichier qui n'existe pas sans l'option ; le format, avec les champs dans l'ordre, l'en-tête, la fin et le nombre de décisions ; la concordance avec le journal (plus de 1000 passes rapprochées une par une : pas, partenaire, trajectoire, point visé) ; le dribble rapproché de son duel ; l'attente dans s40 ; la symétrie entre les équipes A et B et entre les deux périodes ; le refus avec le moteur factice, dont l'exemple affiché est réellement lancé.
- Trou 1 (réserve c) : aucun test ne passe à coup sûr par un repli. Le test du format accepte un choix `passe_au_plus_proche` ou `degagement` sans option notée, mais rien ne garantit que ce cas se produit, et le test « choix maximum » saute les décisions sans option. Il faudrait une situation qui force la remise sans partenaire vu, pour vérifier `choix` et `choix_cible`, et le gardien sans passe.
- Trou 2, mineur : quand on choisit l'une des deux anciennes lectures de ligne gardées pour la non-régression (`LigneLueALAncienne` ou `LectureDuPasseurJusquaD`), `reception` vaut 0 au lieu de null. Le match joué normalement n'est pas touché ; à corriger dans la version 2 du format.

(6) « Attendre = 33 % » était-il faux ? La lecture du développeur est cohérente avec le code.
- Dans `GesteDuPorteur`, ligne 130 : pendant `controle.delai`, le porteur reçoit le geste TEMPORISER au premier pas après avoir obtenu le ballon, sans passer par `Decider`. C'est imposé par R31, ce n'est pas un choix.
- Entre deux décisions, la fonction ne rend rien et la Physique poursuit le geste en cours, temporisation comprise.
- La trame montre donc TEMPORISER à chaque prise de balle, plus toutes les poursuites. Compter ce geste dans la trame mesure surtout le nombre d'obtentions, d'où environ 1760 débuts par match, contre 193 attentes réellement choisies sur 4213 décisions (graine 42).
- Nuance à transmettre à `design-equilibrage` : ce n'est pas un choix, mais le porteur reste bien immobile pendant `controle.delai` à chaque réception, sous pression comme ailleurs. Si un spectateur voit des porteurs « qui attendent », la cause est sans doute ce délai de contrôle, pas la note de la temporisation.

RÉSERVES (à faire à la prochaine tâche sur ces fichiers, ce qui fera passer le format en version 2)
a. Ajouter la distance au plus proche adversaire de champ, ou retirer le gardien du calcul, pour être cohérent avec R35 et R47. Prévenir `qualite-simulation` que les chiffres « sous 3 m » actuels comptent le gardien.
b. Si l'outil doit durer, `tech-architecte` reporte le format `notes-du-porteur` dans `specs/modele-de-donnees.md`. Aujourd'hui, il n'est décrit que dans le LISEZMOI et en tête du code. À la même occasion, mettre `reception` à null dans les anciennes lectures de ligne.
c. Ajouter un test qui force chacun des deux replis, R50 et R71.

POUR LES AUTRES ÉQUIPES (le CEO les sollicite)
- `qualite-simulation` : relancer la mesure sur les 12 graines (seules 42 et 18 sont faites), en tenant compte de la réserve a. Corriger le rapport précédent sur « attente 33 % ».
- `design-equilibrage` : les signaux du développeur, que je trouve fondés vu le code : le porteur prévoit 0,73 de réussite pour une passe sous pression, alors que le moteur en réussit 0,89 ; le dribble n'est proposé que si l'adversaire est à moins de 2 m et devant le porteur ; le dégagement, avec sa note fixe de 0,02, est choisi 126 fois sur 127 quand il est proposé.

POUR RAPHAËL
- Commande à copier : `./simu match --graine 42 --notes-du-porteur`
- Ce que tu dois voir : `Empreinte : a31f.2919.28da`, exactement comme sans l'option, puis la ligne « Notes du porteur écrites dans : sorties/matchs/match-42.decisions.jsonl (4213 décisions ; … ) ».
- Si l'empreinte est différente avec l'option, l'outil a modifié le match : copie le message et donne-le au CEO.

MON AVIS DE CHEF : c'est un bon outil de mesure. Il est neutre pour le moteur, et le test de neutralité est le bon. Les chiffres qu'il produit sont fiables à condition de savoir que la distance « sous 3 m » compte le gardien. Il a déjà corrigé une erreur de diagnostic (l'attente) : c'est exactement à ça qu'il sert.
