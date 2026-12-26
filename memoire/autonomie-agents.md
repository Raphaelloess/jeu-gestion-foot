# Autonomie des agents et journal de validation

Idée tirée de la vidéo « Mon Infrastructure Agentique Expliquée Entièrement » (Gauthier, vue le 2026-12-26) : un agent gagne sa confiance par ses validations, et chaque refus enseigne quelque chose. Adopté par Raphaël le 2026-12-26 (score + règle 80 % de code). **Ne change ni l'organisation ni les fiches des agents** : c'est un outil de suivi du CEO.

## Comment on note

À la fin de chaque tâche (étape 6 de `mission`), le CEO ajoute une ligne au journal ci-dessous pour chaque agent lancé :

- **OUI** : accepté du premier coup par la Qualité / le CTO / Raphaël (réserves non bloquantes comprises).
- **NON** : repris ou refusé. Écrire en une phrase **pourquoi** (c'est le retour qui compte) et où la leçon est rangée (voir règle 80 % de code, `methode-eprouvee.md` §2).
- Le score d'un agent = OUI sur le total de ses lignes, repris dans le tableau.

## Ce que le score change

Jamais la qualité exigée, seulement l'étendue de la relecture, pour économiser les tokens du forfait 100 $ :

| Score (au moins 8 lignes) | Relecture |
|---|---|
| 90 % et plus, sans NON sur les 3 dernières | Qualité ciblée sur ce que la tâche change ; pas de relecture complète du chef |
| 60 à 90 % | Relecture normale (étape 3 de `mission`) |
| Moins de 60 %, ou NON récent | Relecture complète, consigne plus détaillée, leçon cherchée avant relance |

Tout code du moteur reste soumis à Qualité + CTO, quel que soit le score. Un agent « fiable » n'est jamais dispensé de vérification, seulement de la relecture large. Moins de 8 lignes : pas de score, relecture normale.

## Tableau (à tenir à jour par le CEO)

| Agent | OUI | NON | Score | Dernière leçon |
|---|---|---|---|---|
| (vide : les lignes se remplissent à partir de la prochaine tâche) | | | | |

## Journal de validation

Une ligne par validation ou refus, la plus récente en haut. Format : `AAAA-MM-JJ | agent | tâche | OUI/NON | par qui | pourquoi (si NON) | où la leçon est rangée`.

- (rien encore)
