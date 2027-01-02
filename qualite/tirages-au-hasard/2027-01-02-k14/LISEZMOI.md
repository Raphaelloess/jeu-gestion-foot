# Tirage au hasard K14 du 2 janvier 2027

- Configuration : K14 = `qualite/balayage/2026-12-23/candidate-ensemble-3.txt` (53 lots), commande `./simu match --graine G --lots "$K14"`.
- Tirage des graines : `random.seed(20270102); random.sample(range(201,1000),5)` = 438, 254, 352, 301, 849 (aucune n'est dans la liste interdite 1-16, 42, 18, 101-110, 11, 5).
- Empreintes des 5 matchs : 438 = b33c.3f08.92ff ; 254 = 25c1.70f6.bc3a ; 352 = 47ac.c0d7.51b0 ; 301 = 71db.08cd.4ef0 ; 849 = c985.d9d7.7a46.
- Liste d'où vient le tirage : `liste-complete.txt` (1 819 événements, un par ligne, numérotés graine-numéro), construite par règles dans `tirage.py` (tir = événement « tir » sans but de la même équipe dans les 8 s ; but ; corner ; coup franc ou penalty ; duel ; perte de balle = possession gagnée par interception ou tacle, joueur = celui qui perd ; passe-clé = passe reçue suivie d'un tir de la même équipe dans les 4 s ; arrêt du gardien).
- Tirage : `random.Random(20270103)` ; pour chaque match, 2 fois : une catégorie au hasard parmi celles présentes (pour qu'une catégorie très fréquente, comme les pertes de balle, n'écrase pas les autres), puis un événement au hasard dans la catégorie ; deux actions d'un même match ne se chevauchent pas (plus de 30 s d'écart) ; l'ordre des numéros 1 à 10 est mélangé par le même générateur. Résultat : `tirage.json`.
- Le tirage se refait : `python3 -I tirage.py <jeu/sorties/matchs> <ce dossier>` (donne le même résultat) ; `clips.py` fabrique les vidéos.
- Jugement qualité : `jugement-qualite.md` (à ne pas montrer à Raphaël avant qu'il ait jugé).
