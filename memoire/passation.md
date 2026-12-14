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
