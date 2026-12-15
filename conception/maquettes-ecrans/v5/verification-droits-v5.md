# Vérification des droits, maquette v5

Date : 2026-12-15. Auteur : responsable droits et conformité. Je ne suis pas juriste : je repère et je documente, je ne rends pas d'avis juridique. Registre : `business/droits/registre-des-licences.md`.

Ce que « relu à la source » veut dire ici : la page officielle a été lue par mon outil de lecture, qui renvoie parfois une copie en cache (dates indiquées). Ce qui n'a pas pu être lu est écrit « NON RELU ».

## Tableau des verdicts

| Point | Verdict | En deux mots |
|---|---|---|
| (a) Poly Haven CC0 | VERT | Page officielle relue : CC0, usage commercial, aucune mention. Reste à noter la source de chaque asset. |
| (b) Images rendues avec Blender / bpy | VERT pour les images, ORANGE pour la chaîne | Blender dit que ce qu'on crée est à nous. Mais bpy est GPL-3.0 : ne jamais le livrer dans le jeu. |
| (c) Polices Barlow Condensed, Source Sans 3, Caveat | ORANGE | Les trois sont OFL 1.1 (fichiers OFL.txt relus). Deux précautions : nom réservé « Source », conversion WOFF2. Page FAQ Google Fonts non lisible. |
| (d) Icônes et textures faites par nous | VERT sous condition | Rien à vérifier en ligne ; condition : aucune copie d'un set existant. |
| (e) Homonymies des noms | ORANGE | Aucun club ni joueur trouvé, mais mon moteur de recherche est faible sur les guillemets ; un homonyme (« Mas de Valbrune ») existe. |
| (f) Registre | FAIT | Créé, il manquait. |

## (a) Poly Haven

- Page : https://polyhaven.com/license, lue le 2026-12-15 (copie de l'outil du 2026-12-15 14:48 UTC).
- Termes relevés (en anglais, tels que rendus par l'outil) : « Our assets are all licensed as CC0, which is effectively Public Domain even in jurisdictions that do not support the Public Domain. » ; « You can use our assets for any purpose, including commercial work. » ; « You do not need to give credit or attribution when using them (although it is appreciated). » ; redistribution possible, y compris « in a product you sell ».
- Couvre : modèles, textures, HDRI (« our assets ») : la page ne les détaille pas un par un dans ce que j'ai lu ; à la lecture je ne peux pas affirmer que chaque catégorie y est nommée. Poly Haven se présente comme 100 % CC0 pour ses assets.
- Points d'attention :
  - Le site (hors assets) est protégé ; le « web scraping » sans accord est interdit par les conditions d'utilisation. Télécharger via l'API officielle (api.polyhaven.com, cité par le brief) n'est pas du scraping, mais je n'ai PAS relu les conditions de l'API : à vérifier avant un téléchargement en masse. Le brief dit l'accès fonctionnel, pas autorisé.
  - Pas d'obligation de source, mais le brief en exige une : noter pour chaque asset l'URL de sa page et l'auteur affiché (modèle de ligne dans le registre).
  - Les conditions ne disent rien de l'entraînement d'IA ; sans objet pour nous.
- Verdict : VERT.

## (b) Blender et le paquet bpy

- Blender : https://www.blender.org/about/license/ (lu le 2026-12-15, date de copie inconnue). Citation rendue : « What you create with Blender is your sole property. » et les œuvres, y compris fichiers .blend, sont « free for you to use as you like ». Les images rendues ne sont donc pas soumises à la GPL du logiciel.
- bpy : https://pypi.org/project/bpy/ (copie du 2026-12-14 15:01 UTC) : licence « GPL-3.0 », version 5.3.1 confirmée. La documentation Blender du module Python n'a pas pu être lue (accès refusé à l'outil) : NON RELU.
- Conséquence pratique, à valider par un juriste : GPL-3.0 vise la distribution du logiciel. Nous ne distribuons que des images (PNG/WebP/JPEG). Donc : ne jamais mettre bpy, Blender ou ses fichiers dans le jeu livré. Le script de rendu que nous écrivons reste dans le dépôt (outil de fabrication). Si un jour le dépôt est publié avec un script important `bpy`, la question GPL se repose.
- Question restante pour un juriste : l'énoncé de Blender est-il suffisant pour les images produites via le paquet `bpy` (pip) plutôt que via l'application ? Je n'ai trouvé aucune source distincte. Ajoutée à `business/droits/questions-pour-un-juriste.md` à faire par le chef (voir « Ce qui reste »).
- Verdict : VERT pour les images ; ORANGE pour la chaîne tant que la question ci-dessus n'est pas tranchée.

## (c) Polices

| Police | Copyright relu | Licence | Nom réservé | Source relue |
|---|---|---|---|---|
| Barlow Condensed | 2017 The Barlow Project Authors (github.com/jpt/barlow) | OFL 1.1 | non | OFL.txt du dépôt google/fonts, copie du 2026-10-29 |
| Source Sans 3 | 2010-2020 Adobe | OFL 1.1 | OUI : « Source » | idem, copie du 2026-10-05 |
| Caveat | 2014 The Caveat Project Authors | OFL 1.1 | non | idem, copie du 2026-12-01 |

- Les pages github.com (arborescence) et la FAQ Google Fonts n'ont pas pu être lues (accès refusé, contenu absent) : NON RELU. Je n'affirme donc pas ce que dit Google Fonts de l'auto-hébergement ; je m'appuie sur l'OFL elle-même.
- FAQ officielle de l'OFL, https://openfontlicense.org/ofl-faq/ (copie du 2026-12-15) : vendre un logiciel contenant la police, y compris un jeu, est permis (1.4) ; le logiciel n'a pas à être libre (1.3) ; la police ne se vend pas seule (1.6) ; copyright et texte de licence doivent accompagner la police embarquée (1.20), par exemple dans un écran « À propos » ; les textes ou images composés avec la police n'ont pas d'obligation de mention (1.1.2).
- Auto-hébergement : rien dans l'OFL ne l'interdit, c'est la redistribution permise. Mettre les fichiers dans `maquette/`, pas de lien vers un CDN (conforme à la direction artistique et à la vie privée). Joindre les trois `OFL.txt`.
- WOFF2 : la FAQ (2.2, 2.2.1) dit qu'une conversion est normalement une modification ; elle est tolérée sous son nom d'origine seulement si les données de la police ne changent que par la compression et si les métadonnées sont gardées. Beaucoup d'outils ne respectent pas cela. Donc :
  - le plus sûr : récupérer les WOFF2 déjà fournis par la source officielle ou, à défaut, convertir sans retirer de glyphes ni de métadonnées ;
  - Source Sans 3 : ne pas la sous-ensembler ni la modifier en gardant le nom, à cause du nom réservé « Source » ; si modification, la renommer sans « Source » (question pour un juriste ci-dessous).
- Ressemblance avec la police de Football Manager : GT America (voir l'index des recherches). Ces trois polices ont des auteurs et des dessins différents ; je ne peux pas comparer les formes de lettres ici. Pas de signal de risque : GT America n'a pas de lien avec elles.
- Verdict : ORANGE (licence VERTE, mais deux précautions de conversion et pages Google non relues).

## (d) Icônes et textures faites par le projet

- Rien à lire en ligne. Condition : aucune icône copiée même en partie d'un set (Lucide, Material, Feather…) ; textures générées par code seulement. Le texte « CONFIDENTIEL » n'est pas une marque ; les tampons sont du texte en Barlow Condensed.
- L'originalité ne se prouve pas par recherche : garder dans le dépôt les fichiers sources avec date de création.
- À VALIDER PAR RAPHAËL : quelle licence donner aux icônes du projet (la direction artistique dit « CC0 à indiquer », ce qui les donnerait à tout le monde, y compris à un concurrent ; « tous droits réservés » est l'autre option).
- Verdict : VERT sous condition.

## (e) Homonymies de noms fictifs (recherche web)

Résultats, avec leurs limites. Mon outil de recherche gère mal les guillemets : il renvoie des annuaires de clubs amateurs sans correspondance exacte. Une absence de résultat n'est donc PAS une preuve d'inexistence.

| Nom | Ce que j'ai trouvé | Verdict |
|---|---|---|
| Valbrune (club US Valbrune) | Aucun club de football de ce nom. Homonymes réels non sportifs : « Mas de Valbrune », domaine viticole à Tressan (Hérault) (https://www.lesgrappes.com/en/vignerons/u/mas-de-valbrune). Lieux-dits proches : Valbonne, Vallonbrun. Un club « US Valbonne Sophia Antipolis » existe : proche mais différent d'une lettre-et-demie. | ORANGE : sonorité proche de « Valbonne » ; garder si Raphaël accepte le risque, sinon changer. |
| Verchamp (AS Verchamp) | Aucun club, aucun lieu trouvé sous ce nom exact ; résultats voisins : Vauchamps, Verchaix, Orchamps. | VERT, avec la réserve de recherche faible. |
| Noms de joueurs de la spec (Valcourt, Chauvet, Pradier, Saint-Aubry, Rivoire, Barral, Escarpit, Colombet, Maury, Delvaux, Roquelaure, Tavernier, Orsini, Belmont, Aubanel, Lemoine) | Recherche par prénom + nom : aucune correspondance exacte trouvée. Mais ce sont presque tous des patronymes français réels et courants ; de vrais joueurs professionnels peuvent porter le même nom complet sans que mon outil les ait remontés. | ORANGE : non vérifié nom par nom. |
| Staff et autres (Carvalle, Valiot, Dessange, Marchetaux, Ferrand, Morin, Wrona, Tessaro, Haverkamp, Rouvier) | Aucune correspondance exacte trouvée avec des personnes du football ; « Ferrand », « Morin » sont des noms très courants. | ORANGE : même réserve. |
| Clubs de D2 (Plaine-Haute, Mont-Clair, Cap-Rouge, Brétigne, Lorvane, Haut-Val, Fontclair, CA Rivasol), La Gazette du Sud | NON RECHERCHÉS (hors du périmètre demandé). Brétigne ressemble à une vraie commune (Brétigny-sur-Orge). | À faire : ORANGE par défaut. |

Remarque : dans le registre fictif, des noms de lieux réels peuvent exister sans problème (beaucoup de clubs réels portent des noms de communes) ; le risque est un club réel de première ou deuxième division au même nom, pas la commune.

## (f) Registre

`business/droits/registre-des-licences.md` n'existait pas : créé (une ligne par ressource, format du skill). Le fichier `business/droits/questions-pour-un-juriste.md` n'existe pas non plus ; je ne l'ai pas créé (hors de ce que la mission demandait), les questions sont ci-dessous pour que le chef les y copie.

## Questions pour un juriste (à reporter)

1. Les images produites par le paquet `bpy` (GPL-3.0) sont-elles libres de toute obligation GPL quand elles sont livrées seules dans un jeu vendu ?
2. Convertir Source Sans 3 (nom réservé « Source ») en WOFF2 sous-ensemblé : le nom doit-il changer ?
3. Conditions de l'API de Poly Haven pour télécharger des dizaines d'assets par script : un accord est-il nécessaire ?
4. Nom « Valbrune » : risque de confusion avec une marque existante (au moins un domaine viticole du même nom) dans un jeu vendu ?

## Ce qui n'a pas pu être relu

- Pages github.com des polices et FAQ Google Fonts (accès refusé ou page vide).
- Documentation Blender du module `bpy` (accès refusé).
- Conditions d'utilisation de l'API Poly Haven.
- Les dates de copie de plusieurs pages sont antérieures à aujourd'hui : un changement récent de licence ne serait pas vu (improbable pour des licences CC0 et OFL).
