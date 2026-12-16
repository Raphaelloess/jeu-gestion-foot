FAIT : lot 1 du cycle 2.6 codé, éteint par défaut. R116 : un milieu ou un attaquant de l'équipe qui défend (ni gardien, ni ligne, ni sortant, ni couvreur) se pose sur le trait ballon – receveur, motif `ombre`, champ `ferme_la_ligne_de`. R117 : les menaces vont, de la plus dangereuse à la moins dangereuse, à celui qui arrive le premier. R118 : une ligne que le passeur lirait déjà fermée (f = 1, même fonction qu'en 2.2f) n'est pas doublée.
Trois interrupteurs (un par règle), réglages `ombre.rayon` 8 m et `ombre.distance_receveur` 2 m (sans source), S65 à S70 avec 11 variantes, 25 tests. `./simu verifier` : `RÉSULTAT : TOUS LES TESTS PASSENT (1722 sur 1722).`
FICHIERS : nouveaux : jeu/src/Match.Agents.Decision/FermerLesLignes.cs, ReglagesDeLOmbre.cs ; jeu/tests/Match.Agents.Decision/TestsDeLaFermetureDesLignes.cs ; jeu/donnees/situations/s65*.json à s70*.json (17) ; jeu/donnees/tactiques/base-442-serrage-8-a-1.json et -8-a-5.json. Modifiés : DecisionDesJoueurs.cs, LaLigneLeMarquageLaCouverture.cs, NomsDesReglages.cs, MoteurAgents.cs, Etat/EtatDuMatch.cs, Etat/ListeDActions.cs, Physique/LeBallonJoue.cs (une ligne : recopie du champ), Donnees/LectureDesSituations.cs, CommandeMatch.cs, CommandeAide.cs, agents.json, LISEZMOI.md, 8 tests existants (comptes 216 → 218, 140 → 157 situations, listes), tests/references/empreintes-agents.json (empreinte des réglages 4098.5011.4780, notée dans « a_lire »).
COMMENT VÉRIFIER (dans jeu/) :
- `./simu match --graine 42` → `Empreinte : 6adb.4c65.52ef` ; `--graine 18` → `6902.564c.223a` (inchangées, lot éteint). Les situations d'avant gardent toutes leur empreinte.
- Lot allumé (signal, pas cible) : `./simu match --graine 42 --avec-fermeture-des-lignes` → `abde.a9d4.c182`, bloc « Fermeture des lignes » : 59405 joueurs-pas `ombre`, 3122 relais, 88 tirs (111 éteint) ; graine 18 → `fdfb.dd82.ccba`, 98 tirs (115).
- `./simu situation s65 --graine 1` (`1d30.ce08.b6fa`) : le rond 8 se pose sur le trait ballon – carré 10 au pas 20, `Motif : ombre` ; `s65-sans-regle` (`941d.eca9.8d0a`) : il ne bouge pas.
- `s66` (`d7e4.c164.6e7f`) : deux ronds, deux lignes fermées (pas 14 et 17) ; `s66-chacun-pour-soi` (`5c6f.c89f.e003`) : les deux sur la même ligne.
- `s67` (`599d.f885.efe8`) : le rond 8 ferme la ligne du carré 11 (celle du 10 est fermée par le rond 6 qui sort) ; `s67-doublon` (`2c21.da13.37dd`) : il double le rond 6.
- `s69` (`4739.0834.eb49`) : le rond 7 reprend la ligne au pas 2 ; `s69-seul` (`7542.5bde.7e5a`) : le rond 8 la lâche au pas 21.
- `s70` (`26b9.d889.3349`) : au pas 32, le carré 6 conduit (aucune passe vers l'avant) ; `s70-sans-regle` (`148d.509b.49a8`) : il passe au carré 11.
- Toutes les commandes, empreintes et pas sont dans le tableau « Fermer les lignes de passe » du LISEZMOI.
À VALIDER PAR RAPHAËL :
- S68 : le programme donne toujours 2 ÉCART, et le moteur fait exactement la même chose. Le rond 8 qui sort passe de « cadrer » à « couper » au pas 16 (redésignation périodique). Il ferme lui-même les lignes vers les carrés 9 et 10, si bien qu'une seule ligne reste en `ombre` au pas 40, pas deux. Lot éteint, le carré 8 joue aussi vers le carré 7, pas vers le 10 ou le 11. Je n'ai pas touché au moteur. La scène doit garder un sortant qui cadre jusqu'au pas 40 et laisser, lot éteint, une ligne ouverte vers le 10 ou le 11 : c'est à `design-technique` de la reprendre avec le programme.
- « f = 1 / pr » est lu comme « f = 1 » seulement : un corps collé au receveur pèse sur la réception (pr) sans fermer la ligne. Ce point est ambigu.
- Point E : à attributs égaux, « le premier arrivé » revient au trajet le plus court jusqu'à son propre point d'ombre.
- Point H (R38) non touché : le texte et le code divergent toujours.
- Ballon en vol : le lot lit le ballon là où il est, et le receveur visé reste une menace jusqu'au contrôle (S68, pas 43). C'est la section 10 de la spécification, à regarder à l'écran.
CE QUI RESTE :
- Visionneuse : le numéro de l'adversaire sur la fiche n'est pas affiché (`ferme_la_ligne_de` est dans le journal). L'affichage n'est pas mon rôle.
- Spec 01 : le tableau des valeurs n'a pas les deux `ombre.*` (le message du test de données y renvoie).
- S68 : la scène est à revoir (voir plus haut).
- Rien n'est commité.
