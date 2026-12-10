# Vérification : étape 1, tâches 1.0a et 1.0b (jeu/, commit 02b12dc)

VERDICT : ACCEPTÉ (trois remarques mineures, aucune bloquante)

## Ce que j'ai réellement fait
- `./simu verifier` : 370 sur 370. `match --graine 42` : 2bc9.97be.63b1. Graine 7 : 9cfa.9147.c61c. Graine 43 : 174b.5453.2b8d (comme LISEZMOI).
- `./simu lot --matchs 1000` : 6 verts sur 6, anomalies 0, seuils c67e.842e.f72c ; les six lignes du tableau sont identiques à celles de `jeu/LISEZMOI.md` (lignes 66 à 71).
- `agents.json` : 183 valeurs, toutes avec valeur, unité et mécanisme. Comparaison automatique à la spécification (tableau, ligne 825 et suivantes) : aucun nom manquant ni en trop, aucune valeur différente. Dix tirées au hasard relues à la main contre la spécification (tir.erreur_angle 4 degrés, degagement.note 0,02, duel_sol.poids_angle 0,15, valeur.max 0,3, tir.perte_angle 0,3, passe.vitesse_max 25 m/s, passe.erreur_vitesse 0,05, degagement.distance 45 m, centre.bonus_role 0,03, ballon.rebonds_max) : valeurs et unités conformes. Les unités ne sont lues à la main que sur ces dix.
- `nettoyer`, dans une copie sous /tmp : ne vide que `sorties/` (fichiers, sous-dossiers) ; deux liens symboliques vers l'extérieur retirés, cibles intactes ; fichiers voisins (src, donnees) intacts ; code 0 ; deuxième passage « déjà vide ».
- Tests qui échouent : une valeur de `loi-normale.json` faussée donne ÉCHEC (369/370, attendu et obtenu affichés) ; une valeur retirée d'`agents.json` donne ÉCHEC (« Expected: 183, Actual: 182 »), code 1.
- Messages : moteur inconnu, moteur non construit, situation inconnue, nom de situation manquant : français, exemple donné, code 1, aucune trace.
- Aucun vrai nom dans `jeu/donnees/` (équipes « Équipe A/B » ; recherche de noms connus vide).
- Copie /tmp supprimée, `jeu/sorties/` vidé par `./simu nettoyer`.

## Constats
1. Tâche 1.0a, 1.0b, critères 2, 3, 5 : conformes. Critères 1, 4, 6 : conformes sous réserve de ce qui suit.
2. Écart mineur : `./simu situation immobile --graine 1` propose en « Exemple » la commande même qui vient d'échouer.
3. Écart mineur : le test des 183 valeurs affiche un message brut d'assertion (« Values differ »), sans dire quoi faire (lecteur : développeur, pas Raphaël).
4. Les noms réservés lèvent une `InvalidOperationException` (EcritureDuJournal.cs, l. 299), hors des erreurs capturées par `Application.cs` : si un jour un champ réservé arrivait par la commande, l'affichage serait « ERREUR IMPRÉVUE » avec trace. Message lui-même en français, avec la conduite à tenir.

## À reprendre
Rien de bloquant. Points 2 à 4 au choix du CTO.

## Non vérifié
- Départ refusé par le moteur factice et nom réservé : inatteignables par la ligne de commande (aucune situation n'existe) ; vus seulement dans le code et par le nom des tests, non déclenchés.
- Avertissement au-delà de 2 Go : non déclenché (disque limité).
- Mac et Windows (`simu.cmd`) : non essayés.
- Intégrité de `tests/references/` : pas de dépôt git ici ; seulement indirectement par les tests verts.
