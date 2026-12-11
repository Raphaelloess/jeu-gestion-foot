# Vérification : étape 1, tâche 1.4c2, le premier match complet

VERDICT : ACCEPTÉ (aucun écart bloquant ; deux remarques mineures sur la fiche de test, une limite de ma preuve)

## Ce que j'ai réellement fait
- Lu : fiche de mission, ligne et détail « 1.4c2 » du plan, les deux rapports, la fiche de test, R4/R5/R66 de la spécification, `match_complet.py`.
- `./simu verifier` : 805 sur 805 (Linux, 54 s).
- `./simu match --graine N` deux fois pour N = 1, 42, 43, 2026 : empreintes identiques entre les deux essais et égales au rapport et à `tests/references/empreintes-agents.json` : 1 `a5f6.65e2.3a67` (43518 pas, 5329 événements), 42 `2aa2.640e.cc02` (43830 pas, 4953 événements), 43 `ba3d.95b0.56fc` (42725 pas, 5079), 2026 `49a2.628d.905d` (42738 pas, 5201). Ligne « Moteur : agents, version 1 (par défaut) » exacte.
- Factice nommé : `2bc9.97be.63b1`. `./simu rejouer --graine 42` : `2aa2.640e.cc02`.
- Les 55 fichiers de `donnees/situations/` joués (graine 1) : les 55 empreintes figurent dans `jeu/LISEZMOI.md`, sur la ligne de la situation concernée. `s41` : `e3df.3069.1913`, 10 pas, 4 événements.
- `python3 specs/moteur-de-match/calculs/match_complet.py` sur les journaux 1, 42, 43, 2026 : aucun écart. Score 42 : 31 à 32, 171 tirs, 73,0 minutes.
- Mon propre script (`/tmp/verif/analyse2.py`, supprimé avec le reste) sur le journal et les trames des quatre graines.
- Essai de casse dans une copie sous /tmp (supprimée) : `remise.distance_adverse` 9 → 3.
- Page `match-42.html` avec Playwright (Chromium, sans option).
- `./simu nettoyer` : « sorties/ vidé : 304.5 Mo libérés (118 fichiers) ».

## Constats
1. Existence et complétude : conformes. Les six points du détail 1.4c2 sont présents : `base.json` existe, le défaut est agents/base, `empreintes-agents.json` existe, le test du plafond de 150 Mo est dans « Références agents ».
2. Spécification (graine 42, mon script, puis `match_complet.py`) : 22 joueurs par ouverture, chacun dans son camp ; adversaires à 9 m ou plus du ballon (période 1 et 2, quatre graines) ; lignes d'ouverture dans l'ordre `debut_de_periode`, `possession`, `phase`, `remise_en_jeu`, au pas 0 puis au pas 21541 ; A engage, puis B ; sens {A:1,B:-1} puis {A:-1,B:1} ; aucun motif ni geste dans la trame d'ouverture, aucun autre événement à ce pas ; seconde période ouverte au pas qui suit `fin_de_periode` (21540 → 21541) ; dernier événement = `fin_de_periode` de la période 2 (43830), rien après ; horloge de jeu effectif 16 800 pas par période, 33 600 au total, sur les quatre graines.
3. Anomalies sur 4 graines : joueur hors terrain 0 ; pas sauté 0 ; ballon « tenu » avec deux porteurs 0 (le champ porteur est unique, et le ballon est toujours à moins de 1 m de son porteur) ; `anomalie_technique` 0 ; vitesse au-delà du maximum 0. Précisions : la vitesse maximale lue est 7,0 m/s (attribut 50, gardien 5 m/s) ; les positions du journal sont arrondies au centimètre, d'où un maximum observé de 7,12 m/s, dans l'erreur d'arrondi (0,14 m/s) ; j'ai exclu le passage du dernier pas de la période 1 à l'ouverture de la période 2 (22 « sauts » qui sont la mise en place voulue). Une seule coïncidence de position (graine 43, pas 9410) : deux joueurs de la même équipe (A9 et A11) à 1 cm l'un de l'autre, le ballon étant tenu par A11 : pas un double porteur.
4. Les tests savent échouer : avec `remise.distance_adverse` = 3, `./simu verifier` donne 12 échecs sur 805 (tests R66, cible de coup d'envoi, références) et l'empreinte de la graine 42 passe à `162c.fd20.9ade` ; message d'échec clair (fichier modifié, empreinte des réglages 2265.f027.2116 attendue, 0d67.3d9a.71d2 obtenue).
5. Page (graine 42) : ouverte, liste de 4953 lignes remplie en 0,57 s, aucune erreur de page ni de console, bandeau d'erreur masqué. 991 lignes « (du X vers le Y) » (autant que les passes). Changement de côté : gardien bleu n° 1 en x = -5050 (gauche) au pas 100, +5050 (droite) au pas 21541 ; la mise en place de la période 2 est atteinte en un pas.
6. Fiche de test : voir ci-dessous.
7. Règles fixes : monde fictif (« Équipe A / B »), aucun vrai nom ; le moteur produit le résultat ; aucune note ni jauge affichée ; rien d'hors périmètre vu.

## Fiche de test, étape par étape
- 1, 2, 3, 7, 8, 10 : exacts (textes mot pour mot). 9 : empreinte et « 10 pas, 4 événements » exacts ; « du 7 vers le 10 » non revu dans le navigateur (je l'ai trouvé nettoyé avant d'y penser ; le rapport de `tech-affichage-match` l'annonce, je ne l'ai pas refait).
- 4 : exact (« (du 8 vers le 9) » est la première passe ; l'exemple « du 8 vers le 10 » de la fiche n'est qu'un exemple, la liste montre 8 vers 9).
- 5 : écart d'écriture. À mi-parcours, la ligne `fin_de_periode` suivie de `debut_de_periode` est à `35:54`, pas à `36:00` (`36:00` correspond au pas 21600, six secondes après l'ouverture de la seconde période). La fiche dit « vers 36:00 » : acceptable, mais l'horloge de jeu effectif y lit 28:00.
- 6 : exact (`fin_de_periode` en dernière ligne, horloge `73:03`).
- Ligne « Match joué : 43830 pas simulés, 4953 événements. » : exacte. Ouverture automatique dans Chrome et GitHub Desktop : non lancés (consigne).

## À reprendre
Rien de bloquant. Remarques pour le CTO :
- Fiche, étape 5 : écrire « vers 35:54 » à la place de « vers 36:00 ».
- Le journal n'est pas trié par pas (une frappe est écrite à son issue) ; `match_complet.py` en tient compte, un futur lecteur devra le faire aussi.
- `visionneuse.js` n'a toujours aucun test automatique (dit par `tech-affichage-match`). Le calque de mi-temps n'existe pas sur la page d'un match (pas de carte de valeur dans l'en-tête) : je ne l'ai pas vu, seul le changement de côté des pastilles est vérifié.

## Non vérifiable
Mac et Safari ; Chrome réel ; lecture animée en ×16 (vérifiée par positions à pas choisis, pas par lecture continue) ; autre terrain que 105 × 68 ; équilibrage (30 à 40 buts par équipe, 153 à 171 tirs : constat, non jugé). À VALIDER PAR RAPHAËL : `phase_arretee` au pas d'ouverture et `attaque_placee` au pas suivant (la liste montre bien `remise_en_jeu → jouee` avant `attaque_placee`).
