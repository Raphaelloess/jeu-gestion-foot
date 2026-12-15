# Vérification des droits : maquettes « façon FM24 »

Responsable droits et conformité. Je ne suis pas juriste : je repère les risques, je ne rends pas d'avis juridique. Fichiers comparés : `charte-fm24.md`, `organisation-fm24.md`.

## Verdict

**Orange, utilisable sous conditions.** S'inspirer de l'organisation générale d'un genre est courant. Copier ce qui rend FM24 reconnaissable est un risque. Dans le doute, on n'utilise pas.

## Libre (convention de genre, pas un privilège d'un seul éditeur)

- Barre du haut, barre latérale gauche, bande d'onglets, contenu en panneaux, tableaux denses avec colonnes personnalisables.
- Thème sombre, sélection de ligne en bleu, vert pour une action positive.
- Bouton principal « Continuer » en haut à droite : une idée de fonctionnement, pas une œuvre.
- Boîte de réception en liste à gauche et lecture à droite.
- Libellés génériques : Effectif, Tactique, Entraînement, Finances, Calendrier, Messages.
- Nos propres valeurs hex et notre propre police.

## À éviter (éléments protégés ou reconnaissables)

- Icônes, écussons, logos, polices, sons de FM : aucun.
- Captures d'écran de FM, y compris dans une maquette ou une page de vente.
- Valeurs hex, dégradés et jeux de couleurs relevés exactement sur FM24, ou une combinaison d'ensemble assez fidèle pour qu'on prenne notre jeu pour FM (risque de confusion, « trade dress »).
- Noms de menus ou de modules propres à la série, repris tels quels : à écarter si on en trouve un.
- Le nom « Football Manager », « FM » ou « SI Games » dans le jeu, la page de vente ou les maquettes publiques. Citer FM comme « jeu de référence » dans un document interne est sans risque ; dans le marketing, non.
- Le code couleur d'attributs 1 à 20 (rouge-vert).

## Comparaison avec nos fichiers

| Point | Fichier | Constat |
|---|---|---|
| Disposition en 5 zones | charte §1, organisation §1 | Libre. |
| Palette sombre | charte §2 | Valeurs à nous, de l'aveu même de la charte (« pas les hex de FM24 »). Libre tant qu'on ne les rapproche pas de FM24 après coup. |
| Bouton Continuer vert | charte §2 | Libre. Notre vert `#3FB36B` est le nôtre : ne pas le « corriger » vers celui de FM. |
| Dégradé du bandeau de club | charte §4 | Le dégradé est calculé à partir des couleurs du club : notre mécanisme. À garder ainsi. |
| Police et icônes | charte §5 | Inter (OFL 1.1) et Lucide (ISC) : voir `verification-droits.md` et le registre. |
| Écart de « sauce » | charte §5, organisation §3 | Point fort : pas d'étoiles, pas de notes. Cela réduit aussi le risque de confusion. |
| Noms d'onglets | organisation §2 | Nos libellés (Vestiaire, Cibles, Bilan des recruteurs) sont à nous. Génériques OK : Sélection, Contrats, Médical. |
| Mentions « FM24 » | les deux | Présentes dans des documents internes : sans risque. À ne jamais reporter dans le jeu ni dans le marketing. |
| Données | organisation | US Valbrune, Marc Valiot, etc. : fictifs. Non vérifiés ici contre des homonymes (voir `noms-fictifs`). |

## Règles pour les maquettes

1. Ne jamais mettre de capture de FM24 dans le dépôt, ni dans une maquette.
2. Ne jamais relever un hex ou un dégradé sur FM24 (pipette, capture). La charte est écrite de mémoire : c'est une protection, à conserver.
3. Chaque ressource entre au registre `business/droits/registre-des-licences.md` avant d'être utilisée.
4. Toute ressemblance qu'on veut « renforcer » se discute ici avant, pas après.
5. Test pratique pour Raphaël : poser notre maquette à côté de FM24. Si un joueur peut les confondre au premier coup d'œil sans lire le texte, on s'éloigne. Au contraire, s'il reconnaît seulement « un jeu de gestion de foot », on est bon.

## À VALIDER PAR RAPHAËL

- Garder l'interdiction de relever des couleurs sur FM24 (recommandé), au lieu de « ressembler beaucoup plus » par copie.
- Question pour un juriste, à ajouter à `business/droits/questions-pour-un-juriste.md` : jusqu'où la ressemblance d'ensemble (couleurs plus disposition) d'un jeu vendu avec un concurrent établi expose-t-elle à une action en concurrence déloyale ou en trade dress, dans les pays où on vendra ? Je n'ai pas modifié ce fichier.

RECHERCHES WEB : droit d'auteur et « look and feel » d'une interface (Lotus c. Borland, Apple c. Microsoft) → recherche faite (une seule, standard) ; le moteur n'a rendu que des titres et des liens, que je n'ai pas ouverts. Le verdict ci-dessus repose donc sur ma connaissance générale, pas sur une lecture de ces sources : à confirmer par un juriste. Liens trouvés : https://en.wikipedia.org/wiki/Look_and_feel ; https://www.wilmerhale.com/en/insights/publications/protecting-a-companys-graphical-user-interface-may-6-2002 ; https://www.wikipedia.com/wiki/Lotus_v._Borland ; https://groups.csail.mit.edu/mac/classes/6.805/articles/int-prop/myers-apple-v-microsoft.html
