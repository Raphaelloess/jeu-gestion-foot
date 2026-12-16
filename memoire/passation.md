# Passation du fil principal (CEO), 2026-12-13 à 7 h (heure de Paris)

À lire par le nouveau fil, juste après `CLAUDE.md`, puis `memoire/priorites.md`. Ce fichier ne remplace pas l'ordre de lecture de CLAUDE.md : il dit seulement où on en est.

## Où on en est

- **Étape 2 du moteur de match (la défense).** Main contient tout jusqu'à 2.2d : 1 030 tests, graine 42 `af5d.9893.72f2` (31 buts, 64 % de passes reçues).
- **Branches.** Toutes les branches de travail sont fusionnées : `etape-2-1e`, `etape-2-2-spec`, `etape-2-2-usure` et `etape-2-2-ballon` peuvent être ignorées.
- **Ce que Raphaël a validé sur son Mac** : 2.2a (8 sur 8), 2.2b (9 sur 9), 2.1e (7 sur 7). La fiche 2.2c et 2.2d est à passer.
- **Les problèmes vus par Raphaël le 13** : trop de passes manquées, de contrôles ratés et de mauvais choix. Le diagnostic du CEO sur le match 42 :
  - 1 307 passes, dont 837 reçues, 454 coupées et 15 sorties ;
  - 133 passes touchées dans les 0,4 s, 321 coupées en route ;
  - 73 réceptions ratées : le contrôle ne compte que pour 13 % des pertes ;
  - 43 % des reprises après une interception ratent (malus de 0,25) ;
  - les deux attaquants se renvoient le ballon chaque seconde ;
  - la ligne défensive se tient à 9,5 m du but, et 84 tirs sur 102 partent sans défenseur sur la ligne de tir.
- **Recherche du 13** :
  - `recherche/statistiques/04-passes-controles-choix.md` : 77 à 86 % de passes réussies ;
  - aucune source publique sur le contrôle raté ;
  - les données ouvertes (StatsBomb, Wyscout 2019) n'ont encore été lues par personne.

## En attente de Raphaël

Voir la section « En attente de Raphaël » de `memoire/priorites.md` :
- la fiche 2.2c et 2.2d ;
- la carte sur les contrôles ratés est **tranchée** (« Oui, taux réels par situation », 6 h 38) : lancer le point 1 de `memoire/priorites.md`.

## Règles de Raphaël à ne pas oublier

Elles sont toutes dans `CLAUDE.md`, `memoire/protocole-mise-a-jour.md` et `memoire/questions-tranchees.md`. Les plus récentes :

1. **Reproduire le vrai foot, jamais viser un chiffre** (2026-12-12). Chaque correction dit le comportement réel reproduit et sa source. Un taux n'est qu'un signal.
2. **Le suivi des étapes est mis à jour après chaque tâche finie**, sans le lui envoyer :
   - `memoire/suivi-des-etapes.md`, copié dans `/mnt/project-files/suivi-etape-1.md` ;
   - puis `python3 outils/suivi-en-page.py` ;
   - puis republication dans l'artefact (slug `48c241bc-1509-4914-b973-796b9dbde0bf`, dernière version `1797123979-223a`) avec `publish_files` depuis `/home/user/suivi/index.html`. `/tmp` est refusé.
3. **Les fils d'équipe sont tenus à jour automatiquement** (2026-12-13) : `python3 outils/regrouper-par-equipe.py`, puis un message au coordinateur avec un résumé de 2 ou 3 lignes par équipe qui a du nouveau.
4. **Chaque intervention d'agent est recopiée mot pour mot** dans `memoire/seances/<dossier>/<agent>.md`. Le hook ne recopie pas les agents lancés en arrière-plan : le CEO les recopie lui-même.
5. **Avant un lancement long, prévenir sur la liste de progression** (« fil muet N minutes »).
6. **Une fiche de test courte en tableau à cocher** après chaque tâche, avec des empreintes vérifiées par le CEO lui-même.

## Pratique technique

- **Modèle de lancement** : celui de la fiche de l'agent (11 sur Fable), sans forcer (règle de Raphaël, 13 décembre).
- **Fusion** : automatique dans main dès l'accord de la Qualité et du CTO (règle de Raphaël, 13 décembre).
- **.NET** : `sudo apt-get install -y dotnet-sdk-10.0` si `dotnet` manque.
- **Pousser** : `git pull -q --rebase origin main`, puis `git -c push.negotiate=true push -q origin main`.
- **Force-push refusé** : fusionner main dans la branche, sans rebase.
- **Outils des agents** :
  - `design-technique` ne lance pas de programme : le CEO lance ses calculs (`specs/moteur-de-match/calculs/`) ;
  - le CTO n'a pas git : lui donner un fichier de diff.
- **Commandes de vérification** : `./simu verifier`, `./simu match --graine 42`, `./simu situation <nom> --graine 1 --sans-ouvrir`.
- **Lot de 1 300 matchs** : environ 1 h 45, jamais à lancer sans raison.


## Mise à jour du 2026-12-14 (14 h 45)

- Le fil CEO tourne désormais sur **Sonnet** (claude-sonnet-5-5), à la demande de Raphaël, qui reste sur le plan à 100 $ (pas d'Ultra le 22). Commits signés « Claude Sonnet 5.5 ». Limite Fable atteinte jusqu'au 20 décembre : les agents Fable (`tech-moteur-ia`) se lancent avec `model: "opus"` en attendant.
- État : l'axe est clos (fiche 9/9). 2.2i (anticiper une passe) codée, corrigée et fusionnée ; sa fiche attend Raphaël. Cartes en attente : lecture du passeur (2.2f) au même défaut. Ensuite : S56 à reposer, 2.3a-b, 2.3c avec R102, R103, R106, R107, 2.4, R113, 2.6.


## Mise à jour du 2026-12-15 (22 h 35 Paris) : passation au fil « Finir la défense du moteur de match »

**Ce qui est fait et fusionné dans main** : R114, notes du porteur, R106/R107, R115 (PR 28, 29, 31, 33). R115 : le cadreur est choisi par temps d'accès au point de cadrage ; 1603 tests ; graine 42 `b318.a678.e3f9`, graine 18 `8708.c627.e00f`. La retouche du va-et-vient (tour 2) est codée mais **éteinte par défaut** (option `--avec-retouche-du-va-et-vient`, clé de situation `regles_allumees`) car elle aggravait (allers-retours 84 → 136, cadreurs dépassés 15 % → 26 %), décision de Raphaël. Fiche R115 passée : 7/7 Oui ; il juge que le cadrage n'est pas toujours le bon joueur, que les défenseurs ignorent les autres menaces, qu'il y a trop d'espace et de lignes de passe : **on ne retouche rien avant la fin de la défense**.

**Consigne de Raphaël (15/12, 22 h 12)** : aller jusqu'au bout de la défense sans s'arrêter sur ses fiches : faire **2.4 (jeu aérien : R108 à R112)** puis **2.5 (2.5a vitesse et 2.5b mesures du lot : fautes, duels aériens, tacles)**, lui envoyer les fiches, **s'arrêter avant le cycle de correction**. Il reproche d'avoir trop retravaillé la 2.3 (jusqu'à 2.3f) : ne plus optimiser en route. Il demande aussi (a) un **bilan chiffré** pour réfléchir au cycle : scores, stats importantes, écart au vrai foot (lot de 10 à 20 graines, pas 100 matchs) ; (b) une recherche sur les **comportements** de vrais joueurs (coachs, tacticiens) plutôt que sur les stats : cadrer/sortir/couvrir, resserrer, ailiers, 1 contre 1, tir sous pression (un joueur tire même s'il peut être contré).

**Ce qui était lancé et l'état exact** :
1. **Recherche comportements : FAITE.** Fiche `recherche/tactique/08-comportements-defense-attaque.md` (24 sources, 8 sujets), rapport dans `memoire/seances/2026-12-15-recherche-comportements/recherche-tactique.md`. Non trouvés : règle de fédération sur qui sort, part des tirs contrés par championnat, fréquence dribble/passe. Non lus (fermés) : Cox, Wilson, YouTube, DFB, FFF. À valider par Raphaël : (a) choisir le sortant selon l'accès et l'angle, (b) un trait d'audace pour le 1 contre 1, (c) un défenseur qui peut perdre un coureur dans son dos. À réutiliser au cycle de correction.
2. **2.4, R108 à R111 (`tech-moteur-physique`, lancé en arrière-plan avec model opus) : INTERROMPU par Raphaël.** Le travail est dans l'arbre de travail, **non vérifié, sans rapport écrit** (le dossier `memoire/seances/2026-12-15-jeu-aerien/` n'existe pas). Fichiers touchés : `jeu/src/Match.Agents.Physique/JeuDeTete.cs` (nouveau), `LeBallonJoue.cs`, `CourseAuBallon.cs`, `PhysiqueDuPas.cs`, `Match.Agents.Etat/EtatDuMatch.cs`, `PhotoDeLInstant.cs`, `Match.Agents/MoteurAgents.cs`, `NomsDesReglages.cs`, `Donnees/LectureDesSituations.cs`, `donnees/reglages/agents.json`, tests `tests/Match.Agents/TestsDuJeuDeTete.cs`, `tests/references/empreintes-avant-jeu-aerien.json`. Commit « WIP » sur la branche `claude/project-thread-fb1d4u`, **pas fusionné**. Le nouveau fil doit soit relancer `tech-moteur-physique` avec la même consigne (R108 à R111, un interrupteur par règle, tout éteint = empreintes `b318.a678.e3f9` / `8708.c627.e00f` et 128 situations inchangées, S58 et S35 mise à jour, tests de sens 1 à 9, LISEZMOI, rapport écrit dans `memoire/seances/2026-12-15-jeu-aerien/`), en lui disant que du code existe déjà à reprendre ou jeter, soit vérifier d'abord avec `./simu verifier`.
3. **Pas encore lancé** : R112 (couvrir celui qui va au duel, Décision : `tech-moteur-ia`, model opus jusqu'au 20/12), S58 dans la spec (spec de 2.4 : `specs/moteur-de-match/01-etapes-1-2.md` lignes ~1974 à 2062, Tour 5 ~2064, relecture technique ~1880 ; les nombres de S58 sont « à la main » : à faire confirmer par le calcul si un écart apparaît), 2.5a/2.5b, le bilan chiffré, R113 (tir de loin).

**Chaîne à suivre pour 2.4** : code Physique (R108 à R111) → CEO vérifie → code Décision R112 (`tech-moteur-ia`) → vérification → Qualité → CTO (diff en fichier) → fiche de test → suivi (artefact `48c241bc-…`, slug sans `shared_live`) → fusion automatique. Puis 2.5, puis arrêt avant 2.6.

**Règles qui s'appliquent encore** : `memoire/methode-eprouvee.md` (§2 erreurs à ne pas refaire) ; fiche de test courte en tableau après chaque tâche (`/mnt/project-files/fiches/`) ; suivi et fils d'équipe mis à jour sans le lui dire ; le fil CEO tourne sur Sonnet, les agents Fable se lancent avec `model: "opus"` jusqu'au 20/12 (rappel 9 h : les remettre sur Fable). Chaque agent écrit lui-même son rapport dans `memoire/seances/<dossier>/<agent>.md` ; chef-cto et design-tactique n'ont pas Write : le CEO recopie. Principes : reproduire le vrai foot avec une source, jamais viser un chiffre ; aucun rôle défensif attribué par règle prédéfinie (« le plus proche »).

## Mise à jour du 2026-12-16 : fil « Finir la défense du moteur de match »

Fait, **fusionné dans main (PR 34 et 35) le 16 à 2 h 30, fiche validée 9 sur 9** : 2.4 complète (R108 à R112), R113, 2.5b ; WIP de l'ancien fil terminé par `tech-moteur-physique`. 1 678 tests. Empreintes : graine 42 `6adb.4c65.52ef`, graine 18 `6902.564c.223a` ; tout coupé (`SansJeuDeTete` + `SansTirDeRepli`) = main `b318.a678.e3f9` / `8708.c627.e00f`. Bilan chiffré : `memoire/bilan-avant-cycle-2026-12-16.md`. Fiche : `qualite/fiches-de-test/2026-12-16-etape-2-jeu-aerien-tir-de-loin-mesures.md`.
**Reste** : Qualité et CTO ont accepté (retouches du CTO au cycle, voir `priorites.md`) ; publication du suivi (artefact) et des fils d'équipe ; 2.5a (vitesse du lot, non demandée par le lot actuel : 4 min 46 s pour 130 matchs) ; puis **stop avant 2.6**. Points ouverts signalés par les agents (aucun traité) : LISEZMOI donne `b430.dba6.47ce` pour `s34-surface --graine 3`, on obtient `49bf.6525.7173` (déjà avant) ; R79 n'écarte pas les joueurs envoyés par R57 (spec ligne 1468) ; commentaire de `JeuDeTete.cs` dit R112 « à coder » ; ligne 3251 de la spec ; gardien B1 ajouté dans s35 ; `axe.distance_danger` à 0 coupe aussi le dégagement ; tirs de repli depuis la surface (19 sur 35).

## Mise à jour du 2026-12-16 (nuit) : cycle de correction 2.6
Lot 1 (R116 à R118) codé, accepté par Qualité et CTO, **fusionné dans main** (éteint par défaut). Fiche de test à passer : `qualite/fiches-de-test/2026-12-16-cycle-2-6-lot-1-fermeture-des-lignes.md`. Lot 2 spécifié, **ne pas coder avant sa validation du lot 1 à l'œil**. Détail et suite : `memoire/priorites.md`. Un écart de S68 reste à rattraper par design-technique : le programme de calcul ne note pas le dribble (le carré 8 dribble A8 puis passe au 7, dans le bruit de décision). Pour le lot 2 : rejouer les exemples 1 à 3 du diagnostic et remesurer avec la mesure de R115 avant tout code.
