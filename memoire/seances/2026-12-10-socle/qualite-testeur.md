# qualite-testeur : fiche de test du socle (2026-12-10)

Mission : `memoire/missions/2026-12-10-socle.md`. Consigne : `memoire/seances/2026-12-10-socle/chef-bon-sens.md`, section 2, complétée par le CEO (266 tests, étape facultative « voir un rouge », nom du navigateur, partie 4 du guide).

```
FAIT : la fiche de test du socle est écrite pour Raphaël, sur son Mac, et recopiée à l'identique
dans le montage du projet. J'ai suivi moi-même les étapes 1 à 15 sous Linux ; aucun bug trouvé.

FICHIERS :
- qualite/fiches-de-test/2026-12-10-socle.md (créé)
- /mnt/project-files/fiches-de-test/2026-12-10-socle.md (copie, identique octet pour octet)
- memoire/seances/2026-12-10-socle/qualite-testeur.md (ce rapport)
Aucun fichier dans qualite/bugs/ : rien à y mettre.

COMMENT VÉRIFIER : lire la fiche. Elle a seize étapes numérotées de 0 à 15, en cinq morceaux de
moins de dix étapes : préparation (0a, 0b, 0c), test 1 (1 à 3), test 2, la page (4 à 9), test 3,
le lot (10), test 4 facultatif, voir un rouge (11 à 15). Pour contrôler mes affichages, depuis
jeu/ : ./simu verifier, ./simu match --graine 42, ./simu rejouer --graine 42 --sans-ouvrir,
./simu lot --matchs 1000 ; ils doivent être ceux de la fiche, mot pour mot.

À VALIDER PAR RAPHAËL :
- La méthode GitHub Desktop de la partie 4 du guide : le guide la marque déjà ainsi, la fiche
  la reprend telle quelle (étapes 18 à 37 du guide).

CE QUI RESTE :
- Tout le Mac : jamais essayé. La fiche le dit étape par étape.
- Le socle doit être envoyé sur GitHub avant que Raphaël commence, sinon le dossier jeu/ ne sera
  pas dans ce qu'il récupère. La fiche le pose comme condition (« le feu vert du CEO »).
```

## Ce que j'ai réellement fait

Machine : Linux, 4 cœurs, kit .NET 10.0.115. Je n'ai modifié aucun fichier du dépôt hors `qualite/` et ce rapport.

| Étape de la fiche | Ce que j'ai lancé | Ce que j'ai vu |
|---|---|---|
| 1 | `./simu verifier`, dans le dépôt puis dans une copie neuve (sans programme préparé) | Dans la copie neuve : la ligne `Préparation…`, puis `RÉSULTAT : TOUS LES TESTS PASSENT (266 sur 266).`, 23 secondes. Dans le dépôt : 14 secondes |
| 2 | `./simu match --graine 42` | Sept lignes, `Empreinte : 2bc9.97be.63b1` |
| 3 | `./simu rejouer --graine 42 --sans-ouvrir`, deux fois | `Identique au journal enregistré : OUI`, même empreinte, page de 7,4 Mo |
| 4 à 9 | La page ouverte dans Chrome sans fenêtre, pilotée par un petit script jetable | Bandeau, 11 ronds, 11 carrés, ballon, 1537 événements ; Lecture : pas 0 à pas 30 en 3 secondes ; Pause : figé ; ×64 : 3 min 16 de match en 3 secondes ; barre au milieu : `45:00` ; clic sur la dixième ligne : `00:36`, pas 367, ligne jaune, cercle rouge (vu sur capture d'écran) ; aucune erreur |
| 10 | `./simu lot --matchs 1000` | Le tableau du LISEZMOI au caractère près, `6 verts sur 6.`, `CORRECT`, 1 min 18 s |
| 11 à 13 | Dans une copie (`/tmp/socle-testeur`), `"valeur": 2,` devient `"valeur": 3,` sous `ballon.hauteur_max`, puis le lot | Quatre lignes changent, et seulement elles (comparaison des deux affichages) : celles de la fiche et du LISEZMOI retouché |
| 14 et 15 | Valeur remise à 2 dans la copie, puis le lot | Affichage identique au premier, hors la durée ; `bbc6.3e4f.e830` |

## Ce que je n'ai pas pu suivre

- L'étape 0 (parties 4 et 5 du guide) : GitHub Desktop, le Finder, le Terminal du Mac.
- L'ouverture automatique de la page : la ligne `Ouverture dans le navigateur…` est lue dans `src/Commande/Commandes/CommandeRejouer.cs`, pas vue à l'écran.
- Safari : la page n'a été vue que dans Chrome.
- L'étape 11, `open -e donnees/factice/reglages.json`, et TextEdit : propres au Mac. J'ai choisi cette commande pour tenir « une action par étape » ; le chemin par le Finder du LISEZMOI est donné en secours.
- Le premier téléchargement de la bibliothèque de tests : elle était déjà sur la machine.

## Ce qui s'écarte de la consigne, et pourquoi

- La consigne numérote de 0 à 4. La fiche garde 0, 1 et 2 ; l'étape 3 de la consigne devient 3 (le Terminal) et 4 à 9 (la page, une action par étape) ; l'étape 4 de la consigne devient 10. Raison : le skill demande une action par étape et pas plus de dix étapes par test.
- Les notes de fin sont six au lieu de trois : s'ajoutent le navigateur (demande du CEO), `sh simu` et l'ouverture automatique.

## Signalé, hors de ma spécialité

- `jeu/sorties/` vidé à la fin (`lots`, `matchs`, `verifier`). Restent deux copies de travail hors dépôt, `/tmp/socle-testeur` et `/tmp/socle-testeur-neuf` : un garde-fou a refusé une de mes commandes de suppression (chemin non résolu), je ne l'ai pas contournée et je n'ai pas supprimé ces copies.
- Le guide, à son étape 45, ne cite pas `jeu` dans la liste attendue (il a été écrit avant le socle). La fiche l'ajoute à l'étape 0b. À voir par `ops-poste`.
- `git status` : `jeu/LISEZMOI.md` modifié et non enregistré (la retouche du CEO), plus les fichiers de la Qualité non suivis.
