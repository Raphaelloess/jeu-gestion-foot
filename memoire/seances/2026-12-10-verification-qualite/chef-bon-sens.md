# Le Head of Common Sense (`chef-bon-sens`)

Vérification indépendante des missions du 2026-12-10 : le plan technique, et les repères du football réel.

Ce fichier ne contient que ce que ce chef a dit, mot pour mot.

## 1. Le plan de vérification

Pas d'outil Agent : je rends le plan. Je n'ai fait aucun contrôle moi-même.

### Plan

```
TÂCHE 1 : vérifier la mission A
  POUR : qualite-verificateur
  LIVRABLE : qualite/rapports/2026-12-10-verification-plan-technique.md
  CRITÈRE : les 7 critères jugés un par un, 8 liens contrôlés, un verdict
  DÉPEND DE : rien
TÂCHE 2 : vérifier la mission B
  POUR : qualite-verificateur, seconde instance
  LIVRABLE : qualite/rapports/2026-12-10-verification-reperes-moteur.md
  CRITÈRE : les 6 critères jugés un par un, 8 liens contrôlés, un verdict
  DÉPEND DE : la fiche statistiques terminée
```

### Consignes (chacune suivie du bloc commun)

**Tâche 1**

« Fiche : memoire/missions/2026-12-10-plan-technique.md. Livrables : technique/plan-technique.md, technique/decisions/2026-12-10-choix-des-technologies.md. Lis le skill plan-technique, les chapitres 07 et 28 du doc, la synthèse de memoire/decisions/2026-12-10-que-construire-en-premier.md. Aucun code n'existe : les commandes se jugent écrites, pas lancées. Contrôle les citations du doc. Relève toute règle du moteur ou seuil fixé. Liens : 8 de la section 4 de la note ; priorité licence, droit de vendre, version, installation Mac. Rapport : qualite/rapports/2026-12-10-verification-plan-technique.md. Une autre instance vérifie recherche/ : n'y touche pas. »

**Tâche 2**

« Fiche : memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md. Livrables : recherche/statistiques/01-reperes-moteur-etapes-1-2.md, recherche/tactique/01-effets-tactiques-etapes-1-2.md. Si le premier est absent ou inachevé, arrête-toi : NON VÉRIFIABLE. Lis le skill fiche-de-recherche et le chapitre 07 du doc. Compte les indicateurs mesurables sans buts, gardien ni coups de pied arrêtés. Pour chaque repère : fourchette, cadre, lien, date, deux sources indépendantes, ou « à vérifier ». Relève toute contradiction entre les deux fichiers et tout seuil de jeu fixé. Liens : 5 de la fiche statistiques, 3 de la fiche tactique ; priorité aux chiffres candidats à seuil. Rapport : qualite/rapports/2026-12-10-verification-reperes-moteur.md. Une autre instance vérifie technique/ : n'y touche pas. »

**Bloc commun**

« Applique revue-de-livrable. Juge chaque critère de la fiche : rempli, non rempli ou non vérifiable, avec la ligne. Ouvre chaque lien avec curl, adresse seule, sans nom du projet ni de personne. Note le code de réponse, puis cherche dans la page la citation ou le chiffre. Classe : CONFIRMÉ, CONTREDIT, PASSAGE INTROUVABLE, INACCESSIBLE. Web bloqué : ne contourne rien, ne confirme rien de mémoire, recopie la commande et l'erreur ; le critère des sources devient NON VÉRIFIABLE et le verdict ne peut pas être ACCEPTÉ. Un seul CONTREDIT : À REPRENDRE. »

### Mal cadré

- Mon équipe n'a aucun outil web, seulement curl par Bash ; `qualite-coherence-doc` n'a pas Bash. D'où le vérificateur seul.
- La fiche B nomme un livrable ; deux fichiers sont rendus, et le critère 4 vit dans le second.
- A, critère 4 : le plan répond « oui pour la porte, non pour les positions ». Condition de retour du board : à remonter à Raphaël.
- Huit liens ne prouvent pas les autres.
