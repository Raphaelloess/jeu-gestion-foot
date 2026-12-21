# Les noms générés (seed 42) reprennent-ils de vrais noms ? (règle M32)

RÉPONSE COURTE : contrôle PARTIEL. Aucun club entier n'est un vrai club connu, mais 2 noms de joueurs générés sont identiques à de vrais footballeurs, et plusieurs lieux sont de vraies villes. Le contrôle exhaustif n'a pas pu être fait (voir la fin).
ÉTABLI LE : 2026-12-21

## Méthode (et limites de l'outil)
- Pas de script disponible dans cette séance (pas de Bash) : lecture directe de `jeu/donnees/monde/noms.json`, lecture des noms de `clubs.json` (lignes 230 à 1002 de la liste extraite, soit anglaise, germanique, ibérique, nordique, slave ; latine vue seulement sur ses ~80 premiers), et recherche par motifs dans `joueurs.json` (champ `nom` puis `prenom`).
- 6 recherches web groupées. Les résultats ne sont que des titres de pages ; je n'ai PAS ouvert les pages. Un résultat = indice, pas preuve.

## Cas réels trouvés
Joueurs (prénom + nom générés = vrai footballeur au profil public) :
- « Tiago Teixeira » : https://www.sofascore.com/player/tiago-teixeira/1897301 ; « Rafael Teixeira » : https://www.soccerway.com/player/rafael-teixeira/pIL0nk4b/transfers/ . Les deux existent dans `joueurs.json`.
- Nom de famille « Teixeira » très porté par des footballeurs (João, Diogo, Ricardo, André : Wikipédia via recherche).
- « Zanetti » : nom d'un footballeur célèbre (Javier Zanetti) et de plusieurs autres (Cristiano, Paolo, Sergio) : https://en.wikipedia.com/wiki/Javier_Zanetti . Généré ici avec Fabio, Gino, Dino, Vito, Nello... (11 occurrences vues), aucun prénom ne tombe sur un des vrais, mais le nom évoque une star.
- Noms allemands « Steinmann », « Hartmann » : de vrais joueurs de ligues allemandes portent ces noms (https://datencenter.dfb.de/en/data-center/people/rico-steinmann/player ; https://datencenter.dfb.de/en/data-center/people/frank-hartmann-45556/player). Prénoms différents de ceux générés : risque faible.
- « Grayson » : un footballeur anglais, Bradley Grayson (https://wikipedia.com/wiki/Bradley_Grayson) ; prénom généré différent.

Clubs et lieux (aucune page ouverte, constats de ma connaissance, À VÉRIFIER) :
- « Valetta » (ville) : quasi-copie de La Valette (Valletta, Malte), qui a un club du même nom. « Unione Valetta » = à retirer.
- « Hrodna » / « Hrodina » : Hrodna est le nom biélorusse de Grodno.
- « Zlatna » : ville roumaine. « Novgrad » : proche de Novgorod / Novigrad.
- Villes allemandes réelles : Dornstadt, Dornburg, Tannheim, Lindheim, Hohenstadt, Waldhausen, Falkenheim, Weissbach. La recherche montre des clubs voisins (FC Dornbirn, FSV Dörnberg) mais n'a pas confirmé « SC Dornstadt », « FC Hohenstadt », « SV Tannheim ».
- Formes de club : « Libertas », « Concordia », « Sokol », « Zora », « Unione », « Atletico », « Deportivo », « Unidos », « Wanderers », « Rovers », « Albion », « United », « City », « Town » sont des mots génériques de vraies cultures de clubs, pas des clubs. Aucun club entier connu repéré sur le motif « forme + lieu inventé » (Terara, Rivia, Sunnbury, Quentham, etc. : racines inventées).

## À retirer ou modifier dans `noms.json`
1. Ibérique `racines_noms` : retirer « Teix » (donne Teixeira, nom courant de footballeurs, deux pairs identiques).
2. Latine `racines_noms` : retirer « Zan » (donne Zanetti).
3. Latine `racines_lieux` : retirer « Val » ou le suffixe « etta » pour ce lieu (donne Valetta).
4. Slave `racines_lieux` : retirer « Hrod » (Hrodna, Hrodgrad, Hrodina) et « Zlat » avec « na » (Zlatna) ; remplacer « Nov » + « grad » (Novgrad).
5. Germanique `racines_lieux` : retirer « Dorn », « Tann », « Hohen » (vraies communes à clubs probables) ; garder le reste sous réserve.
6. Germanique `racines_noms` : « Hart » et « Stein » avec « mann » : à valider (noms très courants, risque faible).
7. Anglaise `racines_noms` : « Gray » + « son » (Grayson) : à valider, faible.

À VALIDER PAR RAPHAËL : jusqu'où va la règle M32 pour les noms de famille courants ? Un nom partagé avec un vrai joueur obscur est inévitable ; je propose de ne retirer que les noms de stars ou les paires prénom+nom exactes d'un joueur référencé (Teixeira, Zanetti).

## Ce qui n'a pas pu être vérifié
- Les 334 clubs un par un : non faits. Les 30 noms de joueurs les plus risqués : je n'en ai testé qu'une vingtaine de noms de famille (non les 30 paires), faute de script ; la liste complète des paires de `joueurs.json` n'a pas été lue.
- Les villes latines et anglaises n'ont pas été cherchées sur le web (racines inventées, risque jugé faible).
- Aucune page ouverte : les liens ci-dessus sont des résultats de recherche. Il faut un script (Qualité/Opérations) qui sorte les noms distincts, puis une vérification par lots.
