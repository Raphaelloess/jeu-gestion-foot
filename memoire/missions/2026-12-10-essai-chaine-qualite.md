# Mission d'essai : la chaîne chef → sous-agent (Qualité)

Date : 2026-12-10. Première mission réelle, choisie petite et sans risque : vérifier que la section « Ce qui le rend différent » de `memoire/contexte-jeu.md` est fidèle au chapitre 1 du doc.

## Ce qui s'est passé

1. Le CEO a lancé `chef-bon-sens` en MODE MISSION avec la fiche.
2. **Le chef n'a pas pu lancer son sous-agent :** dans cette session du cloud, un chef lancé comme agent ne reçoit pas l'outil Agent. Il a suivi le repli prévu : il a rendu son plan (une tâche, pour `qualite-coherence-doc`) et la consigne prête à envoyer.
3. Le CEO a lancé `qualite-coherence-doc` avec cette consigne. Le sous-agent a appliqué son skill et écrit son rapport.
4. La relecture du rapport par le chef n'a pas été relancée : le CEO l'a ouvert lui-même.

## Le livrable

`qualite/rapports/2026-12-10-coherence-contexte-jeu.md` : 41 affirmations, 12 confirmées par le chapitre 1, 0 contredite, 29 dont le chapitre 1 ne parle pas. Verdict : NON VÉRIFIABLE avec le seul chapitre 1 (il fait 19 lignes ; la section résume tout le doc).

## Ce qu'on en retient

- **Les sous-agents marchent :** fiche, skill préchargé, livrable écrit au bon endroit, rapport honnête (il a refusé de dire ACCEPTÉ pour ce qu'il n'avait pas contrôlé).
- **La chaîne directe chef → sous-agent ne marche pas dans le cloud.** La voie qui marche : le chef écrit le plan, le CEO lance les sous-agents, le chef relit. Noté dans le skill `mission`. À essayer sur l'ordinateur de Raphaël, où le comportement peut être différent.
- **La fiche de mission était mal cadrée** (source trop étroite) : le chef l'a vu avant le lancement. C'est le genre de remarque qu'on attend d'un chef.
- Les agents chargés au démarrage de la session avaient encore l'ancienne fiche (2 sous-agents Qualité) : les fiches modifiées ne sont prises en compte qu'à la session suivante.

## Suite possible

Une mission complémentaire sur les chapitres 6, 7, 11, 12, 25 et 29 pour contrôler les 29 affirmations restantes.
