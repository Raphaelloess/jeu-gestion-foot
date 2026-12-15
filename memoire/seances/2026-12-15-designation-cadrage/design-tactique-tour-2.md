# design-tactique : R115, retouche du va-et-vient et alignement de la spécification sur le code

## Tour 2

**Ce qui était faux.** La spécification disait : « un aller-retour A → B → A demande que le porteur change de direction ». C'est faux. La Qualité l'a montré sur 21 cas, et j'ai réécrit le passage dans la spec (« Le va-et-vient : le texte du 15 était faux »). La règle a quatre défauts, le code aucun :
1. le départ arrêté ignore l'élan du candidat (cas B4/B3) ;
2. le seuil du rang 1 bascule au pas près ;
3. le désigné est jugé sur K alors qu'il coupe une ligne ou presse ;
4. le rang 2 compare des k irréalistes.

La protection 3 ne jouait qu'à k exactement égal ; or 15 des 21 cas sont des périodes, avec des k différents.

**La correction proposée (retouche du tour 2, aucune valeur nouvelle).**
- **(1) Temps d'accès lancé.** Une copie du joueur, avec sa position **et sa vitesse**, court vers M_k = K(k × 0,1) selon R8, avec freinage. t_J est le premier k où la copie est posée sur M_k. La course d_J est la **longueur du trajet** de la copie, demi-tour compris.
  - Appuis : la physique du moteur (R7, R8). Le précédent « élan ignoré » de R57, variante 2.1e. G2 : « freiner par petits pas », arriver équilibré (fiche 04).
  - Pour un joueur à l'arrêt, la course est la même qu'avant.
  - Le rang 1 se compare avec la constante de calcul que R8 a déjà (10⁻⁹ relatif), parce que d_J est une somme. Ce n'est pas un réglage.
- **(2) Le rang du désigné se lit sur sa propre cible**, calculée sur P(t) : K ou le point de R98 ; la ligne de coupe ; le porteur s'il presse couvert. L'option est déjà dans la photo.
- **(3) Le désigné garde la sortie tant qu'il n'est pas battu.** À une période, il reste désigné s'il est de rang 1, ou s'il est de rang 2 et que personne n'est de rang 1. Le relais par le cas (e) relu ne change pas.
  - Sources : D4, « le plus proche presse, le suivant ajuste » ; fiche 04, repère 4, « le remplaçant prend la place si le presseur est battu ».
  - Cela remplace la protection 3 et modifie le point 110.
- **(4) Au rang 2, le plus proche du porteur.** C'est la mesure de R75 d'avant R115, réaction comprise. Sources : D1 « the nearest player », D4 « double press ».
- **Le défaut 2 (seuil) n'est pas masqué.** On le mesure, et une question est posée à la Recherche football (point 116).

Pourquoi je n'ai pas mis de marge : le CTO l'a déconseillée, et aucune source n'en donne. La fiche 04 dit « seuil de déclenchement : sans source ».

**Alignements faits dans la spec.**
- Cas limite 3 : P(t) est borné coordonnée par coordonnée ; le porteur prolongé glisse le long de la ligne. Le test 28 fixe cette lecture.
- Test 17, ligne S63 et point 106 « ce qu'il regarde » : `arret-sans-regle` donne A7 seul, avec la même empreinte que `arret`. La scène ne montre aucun écart entre les deux règles, et je donne la raison.
- `sans-regle` : A3 est désigné au pas 11, pas « vers le pas 10 ». Corrigé dans le test 16, la ligne S63 et le point 107.
- Point 105 : l'empreinte de s50-ballon-bas est `319a.0f9a.b300` avec R115, et `a9df.88fd.acbd` avec `SansAccesAuPointDeCadrage`.
- Table de S62 : une note R115 (A4 au pas 2, empreinte `80ad.96cd.ec30`). Points 103 et 104 : « pas 4 » devient « pas 2 ».
- Le « + 1e-9 » du programme est retiré, ce qui le fait comparer comme le moteur ; c'est écrit sous « La mesure ».
- Le désigné en place gagne aussi les égalités au cas (b) : je confirme la lecture du code.
- Mentions périmées mises à jour : « rien n'est codé » (pour R115 du 15), « à créer avec la tâche de R115 », « jamais lancé » (pour les parties 1 à 3).
- Empreintes du 15 recopiées : R115 éteinte, R115 allumée, et les 16 situations changées.

**Le programme `designation_cadrage.py`.**
- Parties 1 à 3 : la règle du 15, inchangée, sauf les 1e-9 retirés et deux contrôles corrigés (A3 au pas 11 ; arret-sans-regle).
- Partie 4 (nouvelle) : S63, S63 `arret`, S57, S62 et S62 `seul`, rejouées avec la retouche. Elle doit donner les mêmes désignations aux mêmes pas, les mêmes positions au pas 40, 0 aller-retour et le test 23 à 0. Elle relève les nouveaux k.
- Partie 5 (nouvelle) :
  - les tests 18, 20 et 21 relus ;
  - les photos 25 (élan), 26 (pressing), 27 (coupe) et 28 (diagonale) ;
  - S64, une grille de 30 mises en place. Le programme retient la première où la règle du 15 reproduit le va-et-vient avec un porteur constant, et contrôle qu'elle n'en a plus avec la retouche.

**À ajouter pour le développeur.**
- Situation S64 `va-et-vient`, avec sa variante `regle-du-15`. Tests 25 à 30.
- Interrupteur `SansRetoucheDuVaEtVient` (nom proposé). Avec lui, le code redonne R115 du 15.
- Empreintes qui doivent rester identiques :
  - avec `SansAccesAuPointDeCadrage` : graines 1 `378c.c486.2da6`, 42 `5f64.729b.7f25`, 43 `4688.cbd5.6546`, 2026 `17e3.28a7.5430`, 18 `f75c.e36f.bc40`, et les 121 situations d'avant R115 ;
  - avec `SansCompensation` en plus : `a31f.2919.28da` et `e392.8343.3336` ;
  - avec `SansTacleNiDribble` en plus : `23da.9090.8cd2` et `bb27.28cf.bbce` ;
  - variantes `s63-sans-regle` `b884.df5f.89d9`, `s63-arret-sans-regle` `43f3.8425.9609`, `s57-sans-compensation` `b34b.4097.4e94`, `s62-sans-compensation` `ea53.1492.2e61` ;
  - avec `SansRetoucheDuVaEtVient` : toutes les valeurs de R115 du 15 (graine 42 `b318.a678.e3f9`, graine 18 `8708.c627.e00f`, etc.).
- Compteurs :
  - (h) les changements de désigné et le taux d'allers-retours pour 100 changements, sur les 5 graines ;
  - (i) le test du porteur figé du CTO, qui range chaque aller-retour en trois classes : porteur, cible ou course ;
  - (j) le détail de chaque aller-retour, hors du journal.
- Demandes à la Technique (f) à (k) : interrupteur, coût de la copie (`tech-performance`), vitesse et option du désigné lues dans la photo, joueur déplacé puis libéré (S64), tests manquants signalés par le CTO.

FAIT : correction du va-et-vient proposée sans valeur inventée (temps d'accès lancé, rang du désigné sur sa cible, garde de la sortie, rang 2 au plus proche), avec ses sources ; phrase fausse et protection 3 corrigées ; spec alignée sur le code.
Programme de calcul mis à jour (parties 4 et 5, S64, photos 25 à 28) ; tests, empreintes, compteurs et points 112 à 116 écrits.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (R115 et sa retouche, cas limites, empreintes, tests 16, 17, 25 à 30, compteurs (h) à (j), demandes (f) à (k), questions à la Recherche, lignes S62, S63 et S64, points 103 à 107, 110, 111, 112 à 116)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/designation_cadrage.py
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-15-designation-cadrage/design-tactique-tour-2.md

COMMENT VÉRIFIER :
- Lancer `python3 specs/moteur-de-match/calculs/designation_cadrage.py` depuis la racine. Compter une à deux minutes. On doit voir en dernière ligne « RÉSULTAT : aucun écart ». Les parties 1 à 3 doivent redonner les mêmes CONFORME qu'au 15. Dans les parties 4 et 5, chaque ligne doit être CONFORME, en particulier :
  - « S64 : la règle du 15 reproduit le va-et-vient… » ;
  - « S64, test de sens 29 : allers-retours avec la retouche… 0 ».
- Recopier dans la ligne S64 de la spec la ligne « À REPORTER S64, mise en place retenue ».
- S'il y a une erreur Python ou des lignes ÉCART, me rendre la sortie. Je n'ai aucun outil pour exécuter un programme : ce code n'a jamais été lancé.
- Lire dans la spec : « Le va-et-vient : le texte du 15 était faux » puis « Retouche du tour 2 », sous R115 ; et les points 112 à 116 dans « À VALIDER ».

À VALIDER PAR RAPHAËL :
- 112 : le défenseur sorti garde la sortie tant qu'il n'est pas battu (proposé), ou bien le choix est refait à chaque demi-seconde au plus rapide.
- 113 : le défenseur compte son élan (proposé), ou bien on garde le départ arrêté.
- 114 : le désigné est jugé sur sa propre cible (proposé) ; le point 109 reste ouvert.
- 115 : au rang 2, le plus proche du porteur presse (proposé).
- 116 : aucune marge au seuil du rayon tant qu'aucune source n'en donne une (proposé) ; deux questions sont posées à la Recherche football.
- Le point 106 reste ouvert, mais aucune scène codée ne montre l'« autre choix ».

CE QUI RESTE :
- Le programme n'est pas lancé : je n'ai pas d'outil d'exécution. Le CEO le lance.
- Les k de la retouche, les empreintes nouvelles et la mise en place exacte de S64 viendront du programme puis du développeur.
- Le code de la retouche est pour `tech-moteur-ia`.
- Les deux questions à la Recherche football sont à poser par le CEO.
- Pas de commit, pas d'autre agent lancé.
- Hors de ma spécialité, à confier par le CTO : la mesure de vitesse de `tech-performance`, le contrôle au chargement des situations par `tech-outils`, et les réserves A et B de la Qualité sur deux tests.
- La baisse des tirs contrés (30 à 12) est signalée par le CTO comme un signal pour moi. Je ne l'ai pas traitée dans ce tour : elle touche le point 109.
- Mémoire utilisateur : non utilisée.
