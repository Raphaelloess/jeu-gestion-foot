PROGRAMME : specs/moteur-de-match/calculs/fermeture_des_lignes.py (jamais lancé, à lancer par le CEO : `python3 specs/moteur-de-match/calculs/fermeture_des_lignes.py`, il doit finir par « RÉSULTAT : aucun écart » ; sinon rendre la sortie à design-technique).

FAIT : relecture technique du lot 1 (R116 à R118, S65 à S70). VERDICT : à préciser. R116 et R117 sont codables avec 11 précisions. R118 telle qu'écrite vide le lot. S68 et S70 sont à revoir avant le code. Le programme rejoue les six scènes pas par pas, avec la lecture écrite de R118 et la lecture proposée, et calcule les notes du porteur.
Défaut principal : le défenseur qui cadre à 2 m du ballon est à moins de 3 m (`passe.couloir_ouvert`) de toute ligne vers l'avant. R118 déclare donc toutes les menaces « déjà fermées » dès qu'un joueur sort. Résultat : S67, A8 reste à sa place ; S68, le lot ne ferme rien. Le passeur, lui, lit ces lignes ouvertes (2.2f, lecture au temps). Proposition G : une ligne est fermée quand le passeur la lirait fermée (f = 1), sans valeur nouvelle.
S70 : le porteur décide au pas 2, avant que les milieux aient bougé ; le lot ne peut rien changer. Proposé : figé 30 pas puis libre. Lot éteint, A8 est déjà à 0,67 m de la ligne vers B10 : B6 jouerait B11, pas B10.
S68 : B9 en (31 ; −3) est aligné avec le ballon et B10 (proposé : (31 ; −6)). 20 pas ne suffisent pas (A10 doit faire environ 11 m) : proposé 40 pas. Positions complètes proposées dans `s68_scene`.
Nombres corrigés : S65 `appel` (B10 à l'arrêt au pas 1 ; au pas 2, D = (30,10 ; 8) et cible (38,52 ; 5,30)) ; S66 (6,35 m et −7,45) ; S67 (couper 0,294) ; S69 (`au_pas` 41, durée 60).
Contradiction préexistante : le texte de R38 exclut les adversaires « entre le porteur et D », le code les compte. L'exemple 3 tient par le code (point H).

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/fermeture_des_lignes.py (créé)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/02-cycle-2-6-lot-1-fermeture-des-lignes.md (note en tête, marques « [relecture] » en section 6 et 9, section « RELECTURE TECHNIQUE 2026-12-16 » en fin)
- /home/user/jeu-gestion-foot/specs/modele-de-donnees.md (motif `ombre`, champ de journal, réglages `ombre.*`)

COMMENT VÉRIFIER : lancer le programme. On doit voir, pour chaque scène, qui ferme quelle ligne et les notes du porteur pour S68 et S70. Trois lignes CONFORME prouvent le défaut de R118 : « relecture : règle écrite, B10 ET B11 sont déjà fermées par A6 » (S67), « toutes les menaces sont déjà fermées » (S68) et « lignes de 20 m … toutes déjà fermées ». La dernière ligne doit être « RÉSULTAT : aucun écart ». Lire ensuite la fin de la spécification : verdict, 11 points à préciser, et la liste de ce que doit coder tech-moteur-ia.

À VALIDER PAR RAPHAËL :
- G. R118 : « déjà fermée » = le passeur la lit fermée (f = 1). Autre choix : 3 m, sans compter le sortant.
- H. R38 : aligner le texte sur le code (le défenseur avant le point de chute gêne le lob).
- E à compléter : à attributs égaux, « premier arrivé » = trajet le plus court jusqu'à son propre point d'ombre. A à D et F sont bien posés.

CE QUI RESTE :
- Lancer le programme (CEO). Une ligne ÉCART sur S68 à 40 pas, S69 (un seul relais) ou S70 figé veut dire que la scène est à revoir.
- design-tactique : trancher G avec Raphaël, valider les scènes revues (S68, S70), dire si un receveur déjà marqué par la ligne (B9) doit rester une menace pour le lot.
- La Technique : dire à quel pas le porteur libéré par `puis_libre` décide.
