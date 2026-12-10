# Vérification : étape 1 du moteur, tâches 1.0c et 1.1 (jeu/, commit 9cb390a)

VERDICT : ACCEPTÉ, avec trois retouches mineures de message ou de documentation (aucune règle fixe touchée, aucun critère de la fiche en échec).

## Ce que j'ai réellement fait
- Lancé : `./simu verifier` (439 sur 439), `./simu match --graine 42` (`2bc9.97be.63b1`), `./simu lot --matchs 1000` (6 sur 6, seuils `c67e.842e.f72c`, anomalies 0), `./simu situation immobile --graine 1 --sans-ouvrir` deux fois (`c437.e914.5f26` les deux fois), puis graines 2 et 99.
- Playwright (Node, `chromium.launch()` sans option, rien installé, fichier local, aucune requête externe) sur `immobile-1.html`.
- Programme jetable : `base-442.json` contre la spécification ; les 22 positions du journal contre la photo.
- Copie jetable sous /tmp : trois altérations (voir contrôle 4). Copie supprimée, `./simu nettoyer` lancé (sorties/ vide).
- Lu : `Match.Agents/MoteurAgents.cs`, `Match.Agents.Physique/PhysiqueDuPas.cs`, `LISEZMOI.md` (passages `situation`), `immobile.json`.

## Constats
1. Il existe : tous les fichiers annoncés sont là. Conforme.
2. Il est complet : ligne 1.1 (état, actions, refus compté, boucle sur trois flux, moteur branché, `gardien` et `gardien_provisoire` dans l'en-tête, `immobile` à 22 joueurs et 50 pas) : présent. Ligne 1.0c : présente. Écarts du rapport (module Physique créé, R88 passée par la commande) : constatés, signalés par l'auteur.
3. Empreinte : `c437.e914.5f26` pour les graines 1, 2 et 99, identique. L'en-tête du journal change (champ `graine`), pas l'empreinte. C'est cohérent : rien n'est tiré, et l'empreinte ne couvre que les trames et événements. À noter : une empreinte indifférente à la graine ne prouve pas que les trois flux fonctionnent ; ils ne sont pas exercés à cette étape.
4. Page : bandeau gris « Moteur agents, version 1 » (fond rgb 217,217,217), 11 ronds bleus + 11 carrés jaunes + ballon, aucune erreur de console ni de page, positions SVG identiques avant et après lecture (pas 50 sur 50). 51 trames toutes identiques, 0 événement.
5. Les 22 positions du journal = photo « sans ballon », hauteur 2, couloir 3 (A : x = u − 52,5, y = −v ; B : rotation de 180 degrés). 0 écart. Le repère respecte la spécification (x à droite, y en haut, v positif à droite).
6. `base-442.json` contre la spécification, par programme : 40 photos distinctes, règle de fabrication (référence + 0,6/0,5 ou 0,7/0,3, bornes 2 à 99 et ±33) vérifiée pour 440 positions, `variantes` null ; 11 × 3 rôles × 16 curseurs tous à 3 ; consignes lues à 3, `relance.type` « mixte », autres consignes et 12 réglages non lus à `null`. 0 écart.
7. Les tests savent échouer : clé `ballon.gravite` retirée, 23 échecs, message nommant la clé ; joueur 7 déplacé de 1 m, 8 échecs et empreinte changée (`d161.76d3.1c40`) ; curseur `tir` mis à 4, 2 échecs ; photo dupliquée, refus avec message.
8. Le résultat avant le moteur : aucune issue tirée puis habillée ; la Physique v1 ne tire rien. Une action impossible produit un événement `anomalie_technique` (issue `refusee`, champs `action` et `raison`), l'action n'a aucun effet, rien n'est corrigé ; le lot compte les anomalies et rend un code non nul si > 0. Ce qui n'est pas construit arrête le match par un message, rien n'est simulé à moitié. Conforme. Non testé (aveu de l'auteur, confirmé) : le geste forcé, « forcé puis figé », la cible imposée.
9. Erreurs : en français, avec la marche à suivre, code 1, sans trace (situation sans nom, inconnue, sans graine, graine « abc » ou négative, option inconnue, clé manquante, photo dupliquée).
10. Règles fixes : aucun vrai nom, monde fictif, solo ; le moteur produit le résultat.

## À reprendre (mineur)
- Erreurs de `situation` « Il manque la graine » et « graine invalide » : l’exemple affiché est « Exemple : ./simu situation --graine 42 » (le nom de la situation manque : la commande recopiée échoue).
- Clé manquante dans `agents.json` : le message dit « Attendu : un objet entre accolades », ce qui ne décrit pas une clé absente.
- `LISEZMOI.md` ligne 84 : `./simu match --moteur agents --graine 42` est dit répondre « pas encore de scénario … (tâche 1.4c) ». Réponse réelle : « Scénario inconnu : « essai » … Scénarios possibles pour le moteur agents : aucun. » (sans 1.4c).
- Connu de l'auteur : la page titre « Match rejoué, graine 1 » pour une situation ; `./simu aide` et le refus de `match` montrent encore l'exemple `situation immobile`.

## Non vérifiable
Mac, Safari, Windows. Lecture visuelle de la page par un humain (j'ai contrôlé le DOM, pas l'œil de Raphaël).
