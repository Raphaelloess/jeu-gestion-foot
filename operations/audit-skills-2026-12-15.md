# Audit des 55 skills, 2026-12-15

Critère de la vidéo de référence : un skill doit avoir réduit une erreur constatée. Mesure faite : taille de chaque skill, nombre d'agents qui le chargent, traces d'usage dans `memoire/` (séances, missions, journal, décisions).

## Constats

- **Coût réel faible.** Un skill pèse 1 à 3,7 Ko (≈ 350 à 900 tokens) et n'est chargé que par l'agent qui le liste dans sa fiche, au lancement de cet agent. Les skills des équipes jamais lancées (Art, Business, Marketing, Joueurs, Production, Opérations hors formateur : 35 skills sur 55, zéro trace d'usage) ne coûtent donc **rien** aujourd'hui. Seules les descriptions apparaissent dans la liste du CEO (≈ 3 à 4 k tokens par session).
- **Les gros postes sont ailleurs** : `board` (13,5 Ko) et `mission` (11,7 Ko) sont lus à chaque usage ; `moteur-de-match`, `code-verifiable`, `spec-jouable`, `diriger-une-equipe` sont chargés par les agents du moteur, ceux qui tournent tout le temps.
- **Preuves d'utilité** (erreurs réellement évitées) : `code-verifiable` (exemples d'erreur qui ne marchent pas, textes périmés, interrupteurs), `moteur-de-match`, `spec-jouable`, `revue-de-livrable`, `fiche-de-test` (cases inexistantes), `simulation-en-lot`, `plan-technique`, `diriger-une-equipe`, `mission`, `board`. Ils ont été réécrits le 15/12 à partir de ces erreurs.

## Décisions

1. **Aucun skill supprimé** : les 35 sans usage sont gratuits tant que leur équipe ne travaille pas (l'équipe Marketing est d'ailleurs gelée jusqu'au verdict de fin de prototype, décision du board du 13/12), et les retirer détruirait une méthode qu'on devrait réécrire.
2. **Règle d'entrée en service** : au premier usage d'un skill resté sans trace, le CEO note dans la mission si l'agent a mieux fait qu'avec la seule fiche. Un skill qui n'apporte rien après deux missions est supprimé ou fondu dans la fiche de l'agent (fait par `ops-formateur`).
3. **Pas de nouveau skill sans erreur constatée sans lui** (règle ajoutée à `/creer-un-skill`).
4. **Chantier suivant, seulement si Raphaël veut gagner encore** : alléger `board` et `mission` (≈ 25 Ko lus à chaque usage) en déplaçant les rappels déjà dans `memoire/methode-eprouvee.md`.
5. **Pas de doublon repéré à fusionner** : les trois skills de suivi (`suivi-budget`, `suivi-des-couts`, `suivi-des-missions`) servent trois équipes différentes.

À refaire quand une équipe aujourd'hui inactive reprend du travail.
