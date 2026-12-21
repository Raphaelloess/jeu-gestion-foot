# Fiche de mission : progression des joueurs (2026-12-21)

MISSION : établir, avec sources, comment un joueur de foot professionnel progresse, vieillit, se fatigue et se blesse, pour que Conception écrive ensuite les règles du jeu.
POURQUOI : Raphaël a décidé de construire le monde du jeu et la progression des joueurs (méthode : mission par équipes, pas de board). Fil voisin « monde du jeu » : génération des joueurs.
COMPORTEMENT RÉEL REPRODUIT ET SOURCE : les agents le trouvent. Sources acceptées : coachs et préparateurs physiques reconnus, publications scientifiques en médecine du sport (revues à comité de lecture), études de fédérations et clubs (UEFA Injury Study, etc.). Interdit : StatsBomb Open Data. Pas de recherche payante. Valeur sans source = marquée « sans source » et numérotée.
LIVRABLE : deux fiches de recherche dans `recherche/joueurs/` (voir ci-dessous), ≤ 40 lignes de rapport chacune, avec lien, chiffre, et « repère pour le jeu » (ce qu'un moteur peut reproduire sans afficher de vérité).
  A. `01-progression-et-vieillissement.md` : courbe d'âge par famille d'attributs (physique, technique, mental, gardien), âge du pic, âge du déclin, dispersion entre joueurs, effet du temps de jeu, de l'entraînement, du professionnalisme, des jeunes (surclassement, éclosion tardive), prédictibilité du potentiel.
  B. `02-charge-forme-blessures.md` : taux de blessures (par 1 000 h, match et entraînement), types et localisations, durées par gravité, récidive, effet de la charge cumulée et de la densité de matchs, âge, récupération, retour anticipé, forme (variations d'un match à l'autre).
CRITÈRES D'ACCEPTATION : chaque repère chiffré a une source citée et vérifiable ; ce qui est « sans source » est listé en fin de fiche ; aucune note globale ni valeur marchande.
SOURCES : `conception/version-independant/03-le-modele-du-joueur.md`, `09-entrainement-et-developpement.md`, `10-medecine-performance-et-sciences-du.md`, `13-formation-et-filiere-jeunes.md` ; `recherche/index-recherches-web.md` (aucune recherche sur ce sujet : rien à relire).
CONTRAINTES : monde fictif ; aucune vérité affichée ; ne pas toucher au code du moteur de match. Une ligne « RECHERCHES WEB : question → fichier » à la fin du rapport.
HORS MISSION : spécification des règles (étape suivante, Conception), code.
SÉANCE : `memoire/seances/2026-12-21-progression-des-joueurs/<agent>.md`.
