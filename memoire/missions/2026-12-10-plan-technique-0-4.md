# Mission : plan technique 0.4 (2026-12-10)

## La fiche

- **CE QU'IL FAUT PRODUIRE** : la version 0.4 de `technique/plan-technique.md`, par retouches ciblées de la 0.3. Elle reporte ce que le socle a établi et prépare l'étape 1 du moteur.
- **ÉQUIPE** : Technique. Un seul sous-agent, `tech-architecte`. Relecture du `chef-cto`, contrôle ciblé de la Qualité.
- **CONSIGNE** : la liste « 4. Plan 0.4 » de la relecture du CTO, à la fin de `memoire/seances/2026-12-10-socle/chef-cto.md`, fait foi.
- **SOURCES** : `technique/plan-technique.md` (0.3) ; `specs/moteur-de-match/01-etapes-1-2.md`, section « Demandes à la Technique » (1 à 17) ; `specs/equilibrage/01-tests-decidables-etapes-1-2.md` (lot à deux scénarios, demandes 12 et 13) ; rapports du socle dans `memoire/seances/2026-12-10-socle/` (les 22 choix de `tech-outils`) ; `jeu/LISEZMOI.md`.
- **CONTEXTE** : jeu de gestion de football solo, monde fictif, C# sur .NET 10 (option A validée). Le moteur produit le résultat, jamais l'inverse. Raphaël ne code pas : tout se vérifie par une commande et un affichage. La durée de développement n'est pas un critère.
- **FAITS NOUVEAUX** : socle validé par Raphaël sur son Mac le 2026-12-10 (266 tests, empreintes identiques entre Linux kit 10.0.115 et Mac à puce Apple kit 10.0.405, lot de 1 000 matchs en 32 s sur 8 cœurs, 1 min 25 s sur 4 cœurs). Raphaël a tranché : les nombres s'affichent avec un point (au plus pratique). Les cinq choix de jeu sont tranchés (`memoire/questions-tranchees.md`).
- **CRITÈRES** : (1) chaque point de la liste du CTO a sa réponse dans le plan, ou est dit reporté avec la raison ; (2) chacune des demandes 1 à 17 est acceptée, refusée ou reportée, avec l'endroit du code concerné ; (3) le découpage de l'étape 1 du moteur en tâches de code, chacune avec la commande que Raphaël lancera et ce qu'il verra ; (4) le plafond de poids du journal et le ménage de `sorties/` ; (5) rien de contraire aux règles fixes ; (6) une liste « à valider par Raphaël » courte.
