# Le CTO (`chef-cto`)

Mission « socle du prototype », 2026-12-10. Ce fichier ne contient que ce que cet agent a dit, mot pour mot.

## 1. Le plan de mission

Je ne peux pas lancer d'agents dans cette session : voici le plan et les trois consignes. Préalables constatés : plan technique 0.3, spécification des étapes 1 et 2, décision de Raphaël du jour. Le socle ne contient aucune règle de jeu : sa spécification est le plan technique, la fiche et ces consignes.

### PLAN (trois tâches de code, en série)

```
TÂCHE 1 : S1 à S3. Squelette de jeu/, lanceur, Noyau, Match.Contrat, Données, moteur factice,
          commandes verifier / match / aide, messages d'erreur, empreintes de référence.
  POUR : tech-dev-simulation
  LIVRABLE : jeu/ (sans Visionneuse, Mesures ni Lot)
  CRITÈRE : critères 1, 2, 5, 7, 8 de la fiche, prouvés par les commandes recopiées
  DÉPEND DE : rien
TÂCHE 2 : S4. Visionneuse et commande rejouer.
  POUR : tech-affichage-match
  LIVRABLE : jeu/src/Visionneuse/, ses tests, le fichier de la commande rejouer
  CRITÈRE : critère 3 ; la page est fabriquée à partir du fichier du journal, et de rien d'autre
  DÉPEND DE : tâche 1
TÂCHE 3 : S5. Mesures, Lot, seuils d'essai, commande lot, LISEZMOI final,
          rapport de livraison refait depuis un dossier nettoyé.
  POUR : tech-outils
  LIVRABLE : jeu/src/Mesures/, jeu/src/Lot/, jeu/donnees/factice/seuils-d-essai.md, jeu/LISEZMOI.md
  CRITÈRE : critères 4 et 6
  DÉPEND DE : tâche 2
```

**Prévu dès le socle, pour ne pas fermer la porte :**
- `equipe` sur tout événement (demandes 1 et 17) ;
- champs propres imbriqués et `null` admis ;
- en-tête et bloc de chaque équipe ouverts aux champs ajoutés (demandes 12 à 14) ;
- trame à un objet par joueur (demande 3) ;
- lecteurs qui ne supposent aucun ordre des `pas` (demande 2) ;
- flux `decision`, `physique`, `arbitre` (demande 6) ;
- empreinte du match calculée hors en-tête (R88) ;
- terrain et nombre de joueurs lus dans l'en-tête, jamais écrits en dur (demande 4) ;
- mesures gardées par match, par équipe et par scénario (lot à deux scénarios).

**Attendra la mission de l'étape 1, après un plan 0.4 :** les situations de test, la loi normale, les calques de la visionneuse, le lot à deux scénarios avec ses dix paquets, les fichiers du moteur `agents`, les demandes 7, 9 à 11, 15 et 16.

## CONSIGNE 1, mot pour mot, pour `tech-dev-simulation`

```
MISSION SOCLE, tâche 1 sur 3 : étapes S1, S2 et S3 du plan technique.
Dépôt : /home/user/jeu-gestion-foot. Tu es le premier : le dossier jeu/ n'existe pas.
Deux autres développeurs passeront après toi, l'un après l'autre : tech-affichage-match
(Visionneuse, commande rejouer), puis tech-outils (Mesures, Lot, commande lot). Ne fais pas leur part.

AVANT DE CODER
1. Lance `dotnet --version`. Tu dois lire 10.0.115 ou un autre numéro en 10.0. Sinon :
   `apt-get install -y dotnet-sdk-10.0`. Le site de téléchargement de Microsoft est refusé par le
   réseau : ne passe pas par lui.
2. Lis, et rien de plus :
   - memoire/missions/2026-12-10-socle.md : la fiche, elle fait foi mot pour mot ;
   - technique/plan-technique.md, ces sections seulement : « Technologies retenues » (surtout
     « Version figée »), « Modules » (premier tableau et ce qu'il garantit), « L'interface unique »,
     « Ce qui joue un match dans le socle : le moteur factice », « Le journal de match » en entier,
     « Arborescence de jeu/ », « Données », « Hasard » en entier, « Lancer et tester » (règle par
     défaut, maquette 1, « Les autres commandes prévues »), « Le socle ». Tu sautes la liste
     d'actions, le verdict, les sauvegardes, le compteur de cycles, les étapes 1 et 2 ;
   - specs/moteur-de-match/01-etapes-1-2.md : seulement « Demandes à la Technique », les demandes
     1 à 17 (vers la ligne 1239), et le paragraphe « Formes communes » de « Sortie : les événements
     du journal » (vers la ligne 1019). C'est pour ne pas fermer la porte, pas pour coder ces règles.
3. Le socle ne contient aucune règle de jeu : ta spécification est le plan technique, la fiche et
   cette consigne. Ne t'arrête pas faute de spécification. Le moteur factice n'est pas le moteur de
   match détaillé : le plan te le confie.

CE QUE TU CONSTRUIS
A. Le squelette (S1)
- jeu/ selon l'arborescence du plan. Un projet par module : Noyau, Donnees, Match.Contrat,
  Match.Factice, Commande. Ne crée ni les modules Agents, ni Zones, ni Visionneuse, ni Mesures, ni Lot.
- Cible net10.0. La version figée : .NET 10 et un numéro de kit minimal, jamais un numéro exact.
  Le Mac de Raphaël aura un kit 10.0.4xx : rien ne doit exiger la série 10.0.1xx. Écris dans ton
  rapport comment tu l'as écrit et ce que tu as pu essayer (ici, un seul kit : dis-le).
- N'active pas « les avertissements sont des erreurs » : un kit plus récent peut en ajouter et
  casser la compilation chez Raphaël. Versions des paquets de test écrites exactement, sans étoile.
- Le lanceur jeu/simu : script sh simple, exécutable (chmod +x), fins de ligne LF. Il marche lancé
  depuis n'importe quel dossier. Il vérifie que dotnet existe et que sa version commence par 10.0. ;
  sinon, message en français qui renvoie à operations/guides/01-installer-le-necessaire.md.
  En usage normal, aucune ligne en anglais à l'écran ; une ligne « Préparation… » est admise.
  Coupe l'envoi de statistiques et la bannière de bienvenue de dotnet.
- jeu/simu.cmd pour Windows : écrit, marqué « non essayé » dans LISEZMOI et dans ton rapport.
- jeu/.gitignore (bin, obj, sorties/) et jeu/.gitattributes (fins de ligne LF).
- Seule la commande verifier a besoin du réseau, la première fois, pour la bibliothèque de tests.
  match ne doit pas en dépendre. Si le téléchargement échoue : message en français qui le dit.
- `./simu verifier` lance tous les tests et affiche un résumé écrit par notre code, en français :
  nombre de tests réussis, nombre d'échecs, noms des tests en échec, puis une dernière ligne sans
  ambiguïté. Ce résumé se tire d'un fichier de résultats, pas de la sortie de dotnet, dont la
  langue change d'une machine à l'autre.
- La Commande range chaque commande dans son propre fichier. rejouer et lot existent déjà dans
  l'aide et répondent « commande pas encore construite » avec un code de sortie d'erreur : les deux
  développeurs suivants ne rempliront que leur fichier.
- Un test d'architecture lit les références entre projets et les compare au tableau « Modules » du
  plan. Un projet de src/ absent du tableau fait échouer le test.

B. Le Noyau (S2)
- Hasard : algorithme public, calcul en nombres entiers, écrit par nous. Jamais System.Random.
  Test contre des valeurs de référence publiées : cite la source. Si tu ne peux pas la relire en
  ligne, écris « valeurs citées de mémoire, non relues ».
- Flux nommés, tirés de la graine et du nom par un calcul à nous (jamais string.GetHashCode, qui
  change à chaque lancement). Les tests utilisent les noms decision, physique, arbitre. Un tirage
  de plus dans un flux ne décale pas les autres : c'est un test.
- Mathématiques : racine, sinus, cosinus, écrits avec + − × ÷ et Math.Sqrt seulement. Interdits
  dans Noyau, Match.Contrat et Match.Factice : Math.Sin, Cos, Tan, Atan, Pow, Exp, Log,
  FusedMultiplyAdd, le type float, les vecteurs du processeur, l'horloge, la langue de la machine,
  le parallélisme, l'ordre de parcours d'un dictionnaire pour produire une sortie. Un test parcourt
  le code de ces trois modules et échoue s'il y trouve un de ces noms.
- Deux tests des mathématiques : justesse contre des valeurs connues, avec tolérance ; puis une
  empreinte au bit près sur une grille fixe de valeurs, enregistrée dans tests/references/. C'est
  elle qui dira sur le Mac si la règle 5 du plan tient.
- Empreinte : une seule fonction, une seule forme courte, la même à l'écran, dans le journal et
  dans les références. Identique d'un système à l'autre.
- La loi normale de la demande 6 n'est pas dans cette tâche. D'autres fonctions doivent pouvoir
  s'ajouter sans toucher à celles-ci.

C. Match.Contrat et le journal (S3)
- La porte unique : jouer(entrée du match) → journal du match. L'entrée a les six champs du plan.
  Les dimensions du terrain et le nombre de joueurs viennent de l'entrée, jamais d'une constante.
  Les réglages tactiques sont un arbre de valeurs opaque pour le contrat.
- Le journal est une suite ordonnée de lignes, dans l'ordre où le moteur les émet. Forme imposée,
  sauf obstacle à me signaler :
  {"type":"entete","format":"journal-de-match","version_format":1,"moteur":{"nom":"factice","version":1},
   "graine":42,"pas_par_seconde":10,"terrain":{"longueur":105,"largeur":68},
   "equipes":{"A":{"nom":"Équipe A","joueurs":[{"numero":1},…]},"B":{…}},"fournit":"continues",
   "reglages_tactiques_non_lus":[…],"empreintes":{"reglages":"…","equipes":"…","tactiques":"…","conditions":"…"}}
  {"type":"trame","pas":0,"ballon":{"position":[0.00,0.00],"hauteur":0.00},
   "joueurs":{"A":[{"numero":1,"position":[-45.00,0.00]},…],"B":[…]}}
  {"type":"evenement","pas":12,"genre":"…","joueur":7,"equipe":"A","position":[1.20,-3.45],"issue":"…", champs propres}
  {"type":"fin","pas":…,"trames":…,"evenements":…,"empreinte":"…"}
- Ce que le contrat doit déjà permettre, sans que le factice s'en serve :
  · equipe (« A », « B » ou null) sur tout événement ;
  · des champs propres qui sont des objets, des listes ou null ;
  · des champs ajoutés par un moteur dans l'en-tête et dans le bloc de chaque équipe (plus tard :
    gardien, ligne_defensive, meneur_ligne, ligne_du_milieu, carte_de_valeur) ;
  · des champs ajoutés par joueur et pour le ballon dans la trame (plus tard : motif, geste, état, porteur) ;
  · un champ pas_fin : le lecteur ne suppose jamais que les événements arrivent dans l'ordre des pas.
- Les positions passent en centimètres entiers à la frontière du journal, par une seule fonction du
  Noyau, et s'écrivent en mètres avec deux décimales à partir de l'entier, avec un point.
- L'empreinte du match porte sur les lignes trame et evenement, dans l'ordre, telles que l'unique
  écrivain du contrat les produit, qu'elles soient écrites dans le fichier ou non. Elle ne porte
  pas sur l'en-tête : un réglage non lu ne doit pas changer l'empreinte du match (R88).
- Les empreintes des entrées (réglages, équipes, tactiques, conditions) se calculent sur les
  valeurs lues, pas sur les octets des fichiers : une fin de ligne changée ne les change pas.
- Le lecteur ignore ce qu'il ne connaît pas et s'arrête sur un version_format plus grand que le sien.

D. Données
- Lecture stricte du plan : clé inconnue, clé manquante, mauvais type, JSON mal formé. Chaque cas
  arrête la commande avec un message en français qui nomme le fichier, la clé ou la ligne, et ce
  qui était attendu. Bibliothèque standard seulement.
- jeu/donnees/par-defaut.json (moteur factice, son scénario) et jeu/donnees/factice/ : réglages au
  format du plan (valeur, unite, mecanisme), scénario, « Équipe A » et « Équipe B » avec des
  numéros, et une tactique d'essai à deux clés, par exemple essai.agitation et essai.inutilise.

E. Le moteur factice
- Vingt-deux pastilles et un ballon, des règles arbitraires tirées de la graine. Aucune règle de
  football, rien de la spécification. Il se nomme « MOTEUR FACTICE » dans tout ce qui s'affiche.
- Il ne lit aucun fichier, ne regarde pas l'heure, n'affiche rien.
- Il calcule en nombres à virgule et passe par les mathématiques et les flux du Noyau (au moins
  deux flux), pour que la comparaison entre Linux et le Mac éprouve vraiment ces deux pièces.
- Au moins quatre valeurs de réglage, toutes dans son fichier, aucune dans le code ; chacune change
  quelque chose de mesurable. La durée du match en fait partie : par défaut, un match complet de
  deux fois quarante-cinq minutes à dix pas par seconde, pour mesurer le vrai poids d'un journal.
- Au moins deux genres d'événements d'essai, au nom préfixé par essai_, dont un qui porte un joueur
  et son équipe.
- Il lit une clé de la tactique d'essai et déclare l'autre dans reglages_tactiques_non_lus.
- Les noms agents et zones sont connus de la commande et répondent « pas encore construit ».

F. La commande match et les messages d'erreur
- `./simu match --graine 42` affiche ce que montre la maquette 1 du plan, et écrit
  sorties/matchs/match-42.journal.jsonl. Options --moteur et --scenario selon le plan.
- L'affichage est le même au caractère près quelle que soit la langue de la machine.
- Messages en français qui disent quoi faire, code de sortie d'erreur, jamais de trace technique
  brute : .NET absent, commande inconnue (avec la liste), graine absente, graine qui n'est pas un
  nombre, graine négative ou trop grande, option inconnue, moteur ou scénario inconnu (avec la
  liste), fichier de réglages absent, fichier mal formé, clé inconnue. Une erreur imprévue affiche
  « copie ce message et donne-le au CEO » avant le détail.

G. Les tests et les références
- Au minimum : même graine, même suite ; même graine, même empreinte de match ; graine différente,
  empreinte différente ; positions écrites ou non, même empreinte ; réglage lu changé, empreinte
  changée ; réglage tactique non lu changé, empreinte inchangée ; un test par message d'erreur.
  Les tests jouent des matchs courts.
- jeu/tests/references/ : les empreintes des graines 1, 42, 43 et 2026 avec les fichiers par
  défaut, et la référence des mathématiques. Un test les recalcule et les compare. Aucune commande
  ne réécrit ce dossier. Si les fichiers de réglages ont été modifiés, le test échoue avec un
  message qui le dit et demande de remettre la valeur d'origine.

H. jeu/LISEZMOI.md, première version : où se placer, verifier, match, aide, et quoi faire si
`./simu` répond « permission denied » (taper `sh simu …`).

CE QUE TU NE FAIS PAS
Aucune règle de football. Rien dans technique/, specs/, operations/. Aucune bibliothèque en dehors
de .NET 10 et de la bibliothèque de tests. Aucun commit : le CEO s'en charge.

AVANT DE RENDRE : lance pour de vrai, et recopie la commande puis tout ce qu'elle affiche
- dotnet --version
- ./simu aide
- ./simu verifier
- ./simu match --graine 42, deux fois ; puis ./simu match --graine 43
- la même commande lancée depuis un autre dossier (cd /, chemin complet du lanceur)
- la même avec LC_ALL=fr_FR.UTF-8 devant : même empreinte, même affichage
- chaque message d'erreur de la liste F ; pour « .NET absent » :
  env -i PATH=/var/empty /bin/sh ./simu aide
- ls -l simu ; la taille et le nombre de lignes du journal de la graine 42 ; ses trois premières
  lignes et la dernière ; le temps que prend un match
Ce qui n'a pas été lancé est écrit « non lancé ».

TON RAPPORT
Le rapport habituel de ta fiche, plus quatre rubriques :
- EMPREINTE DE LA GRAINE 42 SOUS LINUX : la valeur, seule sur sa ligne ;
- COMMANDES LANCÉES : chaque commande et son affichage, recopiés ;
- CHOIX TECHNIQUES À REPORTER DANS LE PLAN : l'algorithme du hasard et sa source, le calcul de
  l'empreinte, l'écriture de la version figée, la bibliothèque de tests et sa version, et tout
  écart avec le plan ;
- POUR LES DEUX DÉVELOPPEURS SUIVANTS : comment lire un journal, où brancher une commande.
Écris ce rapport, mot pour mot, dans memoire/seances/2026-12-10-socle/tech-dev-simulation.md,
puis rends-le.
```

## CONSIGNE 2, mot pour mot, pour `tech-affichage-match`

```
MISSION SOCLE, tâche 2 sur 3 : étape S4 du plan technique, la Visionneuse et la commande rejouer.
Dépôt : /home/user/jeu-gestion-foot. Tu pars de l'état laissé dans jeu/ par tech-dev-simulation.
Après toi, tech-outils écrira Mesures, Lot et la commande lot : ne fais pas sa part.

AVANT DE CODER
1. `dotnet --version` (10.0.x ; sinon `apt-get install -y dotnet-sdk-10.0`), puis, dans jeu/,
   `./simu verifier` et `./simu match --graine 42`. Recopie ce qu'ils affichent. Si l'un échoue,
   arrête-toi et dis-le : tu ne répares pas la tâche 1.
2. Lis, et rien de plus :
   - memoire/missions/2026-12-10-socle.md, critère 3 surtout ;
   - memoire/seances/2026-12-10-socle/tech-dev-simulation.md, la rubrique « POUR LES DEUX
     DÉVELOPPEURS SUIVANTS » et l'empreinte de la graine 42 ;
   - technique/plan-technique.md, ces sections seulement : « Modules » (premier tableau et ce
     qu'il garantit), « Le journal de match », « Lancer et tester » : « Quel moteur, quel
     scénario », la maquette 2 et le paragraphe qui décrit la page ;
   - specs/moteur-de-match/01-etapes-1-2.md : la demande 8 seulement (une ligne, vers 1248), pour
     savoir ce qui viendra, pas pour le faire.
3. Il n'existe ni charte dans art/ ni maquette dans specs/ecrans/ pour cette page, et il n'en faut
   pas : c'est un outil de diagnostic, aucun soin graphique. Ne t'arrête pas pour cela.

CE QUE TU CONSTRUIS
A. Le module Visionneuse (jeu/src/Visionneuse/, modèle dans modele/). Il ne dépend que de
   Match.Contrat. Il reçoit le chemin d'un fichier de journal et fabrique une page HTML : il ne
   reçoit jamais le match en mémoire et ne connaît aucun moteur.
- Un seul fichier HTML autonome : HTML et JavaScript simples, aucune bibliothèque, aucune adresse
  internet, aucune police extérieure. Il s'ouvre par un double-clic, hors connexion.
- La page ne simule rien. Entre deux pas, elle dessine les positions intermédiaires, rien d'autre.
- Ce qu'on y voit : un terrain vert avec ses lignes ; les joueurs de l'équipe A en ronds, ceux de
  l'équipe B en carrés, d'une autre couleur, avec leur numéro ; le ballon ; une horloge ; lecture,
  pause, plusieurs vitesses (un match dure quatre-vingt-dix minutes : prévois des vitesses
  rapides) ; une barre pour se déplacer ; la liste des événements, cliquable ; un panneau
  « En-tête » qui affiche les champs de l'en-tête tels quels, y compris ceux que la page ne connaît pas.
- Le bandeau vient de l'en-tête du journal : moteur factice → « MOTEUR FACTICE », bien visible, en
  permanence. Il n'est pas écrit en dur pour tous les moteurs.
- Les dimensions du terrain et le nombre de joueurs se lisent dans l'en-tête, jamais 105, 68 ou
  onze en dur : plus tard, des situations joueront sur terrain réduit avec quelques joueurs.
- La page trie elle-même les événements par pas, et ignore les champs qu'elle ne connaît pas.
- Si le script échoue, la page affiche en français : « La page a rencontré une erreur : … Copie ce
  message et donne-le au CEO. » Jamais une page blanche.
- Le poids : un match complet a des dizaines de milliers de trames. Range les positions de façon
  compacte dans la page, et mesure le poids du fichier obtenu.

B. La commande rejouer : tu remplis son fichier dans la Commande, là où la tâche 1 a laissé
   « commande pas encore construite ».
- Les deux cas de la maquette 2 du plan : un journal est enregistré pour la graine (« Identique au
  journal enregistré : OUI » ou « NON »), ou aucun (« rien à comparer »).
- Le troisième cas du plan : le journal enregistré vient d'un autre moteur ou d'autres réglages →
  « ce n'est pas le même match », jamais « NON ».
- Elle rejoue le match, écrit le journal, puis fabrique la page à partir du fichier.
- Elle ouvre le navigateur : `open` sur macOS, `xdg-open` sur Linux s'il existe. Si rien ne peut
  s'ouvrir, comme dans cette session, elle ne plante pas : elle donne le chemin de la page et dit
  de l'ouvrir à la main. Une option --sans-ouvrir.

C. Les tests, dans jeu/tests/, lancés par `./simu verifier`
- À partir d'un petit journal écrit pour le test : la page contient le bandeau, le bon nombre de
  joueurs, les positions du journal (relues depuis la page et comparées), aucune adresse internet.
- Un journal sans le moteur factice ne montre pas « MOTEUR FACTICE ».
- Un journal de version plus grande est refusé avec un message clair.
- Les trois cas de rejouer.
- Tu ajoutes ton module au test d'architecture.

D. jeu/LISEZMOI.md : la partie rejouer, en mots simples.

CE QUE TU NE TOUCHES PAS
Noyau, Match.Contrat, Donnees, Match.Factice, tests/references/. S'il te faut vraiment un
changement là, fais le plus petit possible, vérifie qu'aucune empreinte de référence ne bouge, et
écris-le sous « TOUCHÉ HORS DE MA TÂCHE ». Rien de la demande 8 (calques, phase, jeu effectif).
Rien dans technique/, specs/, operations/. Aucune dépendance nouvelle. Aucun commit.

AVANT DE RENDRE : lance pour de vrai, et recopie la commande puis tout ce qu'elle affiche
- ./simu verifier
- rm -rf sorties ; ./simu rejouer --graine 42 (cas « rien à comparer ») ; la même une seconde
  fois (cas « OUI ») ; l'empreinte doit être celle du rapport de la tâche 1
- ./simu match --graine 42 puis ./simu rejouer --graine 42
- le cas « ce n'est pas le même match », en disant comment tu l'as provoqué, puis remets tout en état
- ./simu rejouer --graine abc
- ls -l sorties/matchs/ ; le poids de la page ; une recherche de « http » dans la page
- La page dans un navigateur : regarde si un navigateur sans fenêtre ou Node est déjà présent dans
  la session. Si oui, sers-t'en pour contrôler la page (capture d'écran, ou au moins contrôle du
  script) et dis exactement ce que tu as vu. N'installe rien pour cela. Sinon écris : « page non
  ouverte dans un navigateur : non lancé ». N'écris jamais que la page marche si tu ne l'as pas vue.

TON RAPPORT
Le rapport habituel de ta fiche, plus : COMMANDES LANCÉES (commande et affichage recopiés) ;
CE QUE RAPHAËL DOIT VOIR DANS LA PAGE, point par point ; POIDS MESURÉS (journal, page) ;
CHOIX TECHNIQUES À REPORTER DANS LE PLAN ; TOUCHÉ HORS DE MA TÂCHE.
Écris ce rapport, mot pour mot, dans memoire/seances/2026-12-10-socle/tech-affichage-match.md,
puis rends-le.
```

## CONSIGNE 3, mot pour mot, pour `tech-outils`

```
MISSION SOCLE, tâche 3 sur 3 : étape S5 du plan technique (Mesures, Lot, commande lot), puis le
LISEZMOI final et le rapport de livraison du socle.
Dépôt : /home/user/jeu-gestion-foot. Tu pars de l'état laissé dans jeu/ par tech-dev-simulation
puis tech-affichage-match. Tu es le dernier développeur de la mission.

AVANT DE CODER
1. `dotnet --version` (10.0.x ; sinon `apt-get install -y dotnet-sdk-10.0`), puis, dans jeu/,
   `./simu verifier`, `./simu match --graine 42`, `./simu rejouer --graine 42 --sans-ouvrir`.
   Recopie ce qu'ils affichent. Si l'un échoue, arrête-toi et dis-le.
2. Lis, et rien de plus :
   - memoire/missions/2026-12-10-socle.md : la fiche et ses huit critères ;
   - les deux rapports de memoire/seances/2026-12-10-socle/ ;
   - technique/plan-technique.md, ces sections seulement : « Modules » (premier tableau et ce
     qu'il garantit), « Le poids » dans « Le journal de match », « Données » (réglages, scénarios),
     « Réglages, seuils et compteur de cycles » en entier, « Hasard » règles 6 et 7, « Lancer et
     tester » : « Quel moteur, quel scénario » et la maquette 3 avec ses deux paragraphes ;
   - specs/equilibrage/01-tests-decidables-etapes-1-2.md : seulement « Ce qu'un test qui compare
     deux scénarios demande de plus à l'outil » (neuf points, vers la ligne 557). C'est pour ne pas
     fermer la porte : tu ne construis pas ces neuf points.

CE QUE TU CONSTRUIS
A. Le module Mesures. Il calcule les grandeurs d'un match à partir de son journal et de rien
   d'autre. Il ne connaît aucun moteur.
- Il rend, par match, des quantités élémentaires. C'est le Lot qui résume.
- Une grandeur peut porter sur une équipe : son nom le dit (suffixe _A ou _B).
- Les anomalies techniques : choix provisoire du CTO, à signaler dans ton rapport : ce sont des
  événements de genre anomalie_technique dans le journal, que Mesures compte. Le factice n'en produit pas.

B. Le module Lot
- Il joue les graines 1 à N, ou K à K+N−1 avec --premiere-graine, sans écrire les journaux.
- Plusieurs matchs en même temps, chaque match seul sur son fil, résultats rassemblés dans l'ordre
  des graines. Le tableau est le même avec un fil ou plusieurs : c'est un test.
- Il garde les mesures de chaque match, pas seulement les totaux : plus tard, la règle des dix
  paquets se calculera dessus.
- Il est bâti autour de « un scénario, des graines → les mesures par match », pour que jouer
  plusieurs scénarios sur les mêmes graines dans un seul lot soit un ajout, pas une réécriture.
- Trois façons de résumer, déclarées par grandeur : total divisé par le nombre de matchs, rapport
  de deux totaux, écart typique entre matchs.

C. Les seuils d'essai : jeu/donnees/factice/seuils-d-essai.md
- Un tableau aux huit colonnes du plan (test, grandeur, scenario, minimum, maximum, unite, etape,
  source), que l'outil lit lui-même et que Raphaël peut lire.
- Quatre lignes au moins : une grandeur tirée des événements seuls, une tirée des positions, une
  par équipe ; à elles quatre, elles emploient les trois façons de résumer.
- Source de chaque ligne : « seuil d'essai, sans valeur de football ». Avec les réglages par
  défaut, toutes les lignes sont VERT.
- Les nombres s'écrivent avec un point. Une virgule arrête la commande avec un message qui dit
  d'écrire 2.5 et pas 2,5 (choix provisoire du CTO, à signaler dans ton rapport).
- Ligne mal formée : arrêt, avec le numéro de la ligne.
- Grandeur inconnue : « NON MESURÉ », jamais VERT. Ligne qui nomme un autre scénario que celui
  joué, ou deux scénarios : « NON MESURÉ (scénario non joué dans ce lot) ». Ces deux cas sont
  couverts par des tests, pas par le fichier par défaut.
- L'empreinte du fichier des seuils, affichée avec le tableau, ne dépend pas des fins de ligne.

D. La commande lot : tu remplis son fichier dans la Commande.
- L'affichage suit la maquette 3 du plan : la ligne du lot, les seuils lus et leur empreinte,
  l'avancement, le tableau où chaque ligne finit par VERT ou ROUGE en toutes lettres, « N verts sur
  M », la ligne « Contrôle du code (hors compte) : anomalies techniques », la commande rejouer
  complète pour revoir un match, le chemin du détail, le bloc « À recopier dans le compteur de cycles ».
- N'appelle pas git : la version du code est laissée « à remplir » dans ce bloc.
- Le dossier du lot a un nom tiré du moteur, du scénario et des graines, sans date ni heure : deux
  lots identiques donnent deux tableaux identiques, au caractère près. Si tu affiches une durée,
  elle est sur une ligne à part, qui dit qu'elle varie d'une machine à l'autre.
- Dans le dossier du lot : le tableau, et matchs.csv avec, par match, sa graine, son empreinte et
  ses mesures. L'empreinte d'une graine y est la même que celle de `./simu match` pour cette graine.

E. Les tests, lancés par `./simu verifier` : un petit lot donne deux fois le même tableau ; un fil
   ou plusieurs, même tableau ; une valeur de réglage changée en mémoire change une mesure ; les
   cas NON MESURÉ ; la ligne mal formée ; la virgule ; un journal écrit à la main avec une
   anomalie_technique donne « DÉFAUT ». Tu ajoutes tes modules au test d'architecture.

F. jeu/LISEZMOI.md, version finale, pour Raphaël qui ne code pas
- Où se placer ; ce que fait chaque commande (verifier, match, rejouer, lot, aide), en mots
  simples, avec ce qu'on doit voir.
- La manipulation du critère 4, pas à pas : quel fichier ouvrir, quelle valeur remplacer par
  laquelle, quelle ligne du tableau change, et comment remettre la valeur d'origine.
- « Si ça coince » : permission denied (taper `sh simu …`), première fois lente, bibliothèque de
  tests non téléchargée, kit refusé, message inattendu (le copier et le donner au CEO).
- Ce qui n'a jamais été essayé : le Mac, Windows, simu.cmd.

CE QUE TU NE FAIS PAS
Ni le lot à deux scénarios, ni la règle des dix paquets, ni la colonne de sens, ni
specs/equilibrage/seuils.md. Tu ne touches pas à Noyau, Match.Contrat, Donnees, Match.Factice,
Visionneuse, tests/references/ ; s'il te faut vraiment un changement là, le plus petit possible,
aucune empreinte de référence ne bouge, et tu l'écris sous « TOUCHÉ HORS DE MA TÂCHE ». Aucune
optimisation au-delà de ce qu'il faut pour que 1 000 matchs aboutissent. Rien dans technique/,
specs/, operations/. Aucune dépendance nouvelle. Aucun commit.

AVANT DE RENDRE, 1 : ta tâche. Lance pour de vrai et recopie la commande puis son affichage
- ./simu verifier
- ./simu lot --matchs 1000 (donne-lui le temps qu'il faut ; écris la durée et le nombre de cœurs)
- le critère 4, pour de vrai : copie de sauvegarde du fichier de réglages hors de jeu/ ; une
  valeur changée ; ./simu lot --matchs 1000 : une ligne a changé, dis laquelle ; valeur remise ;
  `cmp` avec la sauvegarde ; ./simu lot --matchs 1000 : tableau identique au premier (`diff`)
- ./simu lot --matchs 20 --premiere-graine 2001
- ./simu rejouer --graine 7 --sans-ouvrir : l'empreinte est celle de la graine 7 dans matchs.csv
- ./simu lot --matchs abc ; ./simu lot --matchs 10 --scenario inconnu

AVANT DE RENDRE, 2 : le rapport de livraison du socle, depuis un dossier nettoyé
Supprime jeu/sorties et tous les dossiers bin et obj de jeu/. Puis, critère par critère, de 1 à 8,
lance la ou les commandes qui le prouvent et recopie la commande et tout ce qu'elle affiche :
- ./simu verifier
- ./simu match --graine 42, deux fois, puis --graine 43
- ./simu rejouer --graine 42 --sans-ouvrir
- ./simu lot --matchs 1000
- ./simu aide
- chaque message d'erreur du critère 8 (.NET absent : env -i PATH=/var/empty /bin/sh ./simu aide ;
  commande inconnue ; graine qui n'est pas un nombre ; fichier de réglages absent ; fichier de
  réglages mal formé), en remettant les fichiers en état après chaque essai
- la liste des dépendances de tous les projets (critère 7)
Ce qui n'a pas été lancé est écrit « non lancé », avec la raison. Vérifie à la fin que le fichier
de réglages est identique à ta sauvegarde.

TON RAPPORT
Le rapport habituel de ta fiche, plus : COMMANDES LANCÉES ; RAPPORT DE LIVRAISON DU SOCLE, critère
par critère ; EMPREINTE DE LA GRAINE 42 SOUS LINUX, seule sur sa ligne, à comparer à celle des deux
rapports précédents ; DURÉES ET POIDS MESURÉS ; CHOIX TECHNIQUES À REPORTER DANS LE PLAN ;
TOUCHÉ HORS DE MA TÂCHE.
Écris ce rapport, mot pour mot, dans memoire/seances/2026-12-10-socle/tech-outils.md, puis rends-le.
```

## À SAVOIR POUR LE CEO

**Au moment du commit**
- Après `git add`, `git ls-files -s jeu/simu` doit afficher le mode `100755`. Sinon `./simu` répondra « permission denied » sur le Mac.
- `jeu/sorties/`, `bin/` et `obj/` ne doivent pas entrer dans le dépôt : contrôle que `jeu/.gitignore` existe.

**Quatre choix que j'ai pris dans les consignes et que le plan 0.3 ne tranche pas**
Ils sont provisoires, à reporter dans un plan 0.4 par `tech-architecte` avant la mission de l'étape 1, avec les demandes 1 à 17.
1. L'empreinte du match ne couvre pas l'en-tête. Sinon un réglage tactique non lu changerait l'empreinte, ce que R88 interdit.
2. Une anomalie technique est un événement `anomalie_technique` du journal, pour que Mesures ne lise que le journal.
3. Les nombres s'écrivent avec un point partout, y compris dans le tableau des seuils et à l'écran. La liste des tests écrit 2,5 : à régler avec `design-equilibrage`.
4. La forme des lignes `trame` : un objet par joueur.

**Personne n'écrit dans `technique/` pendant cette mission.** Chaque rapport porte une rubrique « CHOIX TECHNIQUES À REPORTER DANS LE PLAN ».

**Risques**
- **La page ne sera peut-être vue dans aucun navigateur avant Raphaël.** La session n'en a sans doute pas. Si la Qualité dispose d'un navigateur sans fenêtre, fais-lui ouvrir la page avant la fiche de test.
- **Le kit 10.0.4xx du Mac ne peut pas être essayé ici.** La version figée sera écrite pour l'accepter, mais le premier vrai essai sera celui de Raphaël. Je n'ai pas pu relire la documentation de .NET sur ce réglage : l'outil de documentation ne m'était pas proposé dans cette session.
- **Le poids d'un match est probablement sous-estimé par le plan** (« une dizaine de mégaoctets, non mesuré »). Le factice joue un match complet par défaut pour le mesurer ; les chiffres seront dans les rapports 2 et 3.
- **La tâche 1 est la plus lourde** : cinq modules en un lancement. Si elle revient incomplète, je préfère la renvoyer une fois plutôt que laisser les tâches 2 et 3 bâtir dessus.

**Renvoie-moi après chaque tâche** le rapport et l'état de `jeu/`. Je relis les fichiers avant que la suivante parte : la tâche 2 ne doit pas démarrer sur un contrat de journal que je refuserais.

---

## Relecture du socle (rendue au CEO le 2026-12-10, après les trois tâches, commit 8f147d8)

RELECTURE DU SOCLE (chef-cto, 2026-12-10)

Relu en entier : `jeu/src/Match.Contrat/` (Entree, Moteur, Lignes, EcritureDuJournal, LectureDuJournal, JournalDuMatch), `MoteurFactice.cs`, `CommandeRejouer.cs`, `CommandeLot.cs`, `LotDeMatchs.cs`, `Verdicts.cs`, `MesuresDUnMatch.cs`, `TestsDArchitecture.cs`, `simu`, `global.json`, `.gitignore`. Non ouverts : Noyau, Données, le script de la page en entier, le corps des tests, `LISEZMOI.md`. Rien lancé.

**1. AVIS : oui sous réserve.** Le contrat du journal tient : porte unique, un seul écrivain, ligne de fin écrite par le contrat, empreinte hors en-tête, champs ajoutés partout sauf un endroit (reprise 1). Réserves : les reprises ci-dessous, et l'essai sur le Mac, qui reste le vrai juge.

**2. Critères**
1. Tenu : `tests/Noyau/TestsDuHasard.cs`, `tests/Match.Factice/TestsDuMoteurFactice.cs` (les trois tests exigés existent par leur nom).
2. Tenu sous Linux, Mac non essayé : `JournalDuMatch.cs`, `tests/references/empreintes-factice.json`.
3. Tenu en partie : `CommandeRejouer.cs` fabrique bien la page depuis le fichier ; vue dans Chromium par son auteur seulement, jamais dans Safari, `open` jamais lancé.
4. Tenu : `Verdicts.cs`, `donnees/factice/seuils-d-essai.md`, manipulation recopiée par tech-outils.
5. Tenu : `Moteur.cs`, `MoteurFactice.cs` (aucun fichier, aucune horloge, aucune règle de football).
6. Tenu : les trois rapports, « non lancé » écrit où il faut.
7. Tenu : `TestsDArchitecture.cs` (aucun paquet dans `src/`).
8. Tenu : `simu` et les transcriptions.

**3. Écarts.** Tous acceptés, y compris les 51,6 Mo : le lot n'écrit aucun journal et la page fait 7,4 Mo. Lecteur des seuils dans Lot : accepté, c'est ma consigne qui l'a imposé. Tracés du terrain : 16,50 / 40,32 / 11 / 9,15 / 7,32 dans `visionneuse.js`, conformes à ce que je connais, non relus sur source ; décor sans enjeu.

Trois reprises, avant l'essai de Raphaël, aucune empreinte ne doit bouger :
- **R1, tech-dev-simulation.** Une trame n'a pas de champs ajoutés à son niveau : `EcrireTrame` (`EcritureDuJournal.cs`, l. 99-113) n'en écrit pas, `LireTrame` (`LectureDuJournal.cs`, l. 138-150) les jette en silence. Ajouter `ChampsAjoutes` à `Trame`, avec un test relire-réécrire.
- **R2, tech-outils.** `CommandeLot.cs` l. 134 : le code de sortie 1 en cas de DÉFAUT n'a aucun test. En écrire un au niveau de la commande ; l'étape 1 produira de vraies anomalies.
- **R3, tech-dev-simulation.** Scénario inconnu sous `lot` : l'exemple affiché dit `./simu match` (préparation commune).

**4. Plan 0.4**
- Empreinte hors en-tête : la ligne 287 du plan dit encore « tout ce que le moteur a produit ».
- **Sens d'attaque par période** : le plan 0.3 l'exige dans le journal, le contrat ne le porte pas. Dire où.
- Poids mesuré 51,6 Mo ; il grossira avec le motif et le geste par joueur (demande 3). Fixer un plafond, un remède, et le ménage de `sorties/`.
- Rôle du Noyau (arbre de valeurs, lecture JSON) ; terrain dans `conditions` ; pas par seconde en réglage ; déclarations de `IMoteurDeMatch` ; aucun réel libre dans le journal ; graine jusqu'à 2^53 − 1.
- Hasard, empreinte, version figée, bibliothèque de tests, codes de sortie, cas de `rejouer`, format de la page.
- Les 22 choix de tech-outils, dont la place du lecteur des seuils (ma préférence : Données).
- Coût du lot : un tiers de seconde par match factice ; part de l'écriture en texte à mesurer par tech-performance avant 1.5.
- Demandes 1 à 17.

À valider par Raphaël : le point décimal à l'écran (993.66).

**5. Qualité, en priorité**
1. Fiche du Mac : `verifier` (références et empreinte des mathématiques), graine 42 = `2bc9.97be.63b1`, kit 10.0.405 accepté, page dans Safari, ouverture automatique.
2. Ouvrir elle-même la page d'une autre graine et comparer des positions au journal.
3. Vérifier que les tests savent échouer : empreinte, réglage non lu, références.
4. Valeurs citées de mémoire : FNV-1a, SHA-256 de « abc », constantes de fdlibm.
5. La manipulation du critère 4 en suivant `LISEZMOI.md` seul, que je n'ai pas relu.

Pour le CEO : je n'ai pas pu contrôler le commit (mode 100755 de `jeu/simu`, absence de `bin`, `obj`, `sorties`).
