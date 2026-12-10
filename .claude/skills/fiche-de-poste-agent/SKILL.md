---
name: fiche-de-poste-agent
description: Méthode de l'équipe Opérations pour rédiger la fiche d'un nouvel agent ou ajuster celle d'un agent existant.
---

# Rédiger une fiche d'agent

Un agent de plus n'est utile que s'il fait un travail que personne ne fait. La proposition va dans `operations/propositions/` ; le CEO l'installe après accord de Raphaël.

## La méthode

1. **Établis le besoin** à partir des missions : quel travail a manqué, ou a été mal fait faute de spécialiste ?
2. **Vérifie qu'aucun agent ne le couvre déjà** dans `ORGANIGRAMME.md`. Si c'est proche, on ajuste l'existant.
3. **Écris la fiche** sur le modèle des agents de la même équipe : spécialité, chapitres du doc, livrables et leur dossier, limites.
4. **Donne le moins d'outils possible :** lecture seule pour qui contrôle ; pas d'accès au web sans besoin.
5. **Rattache ses skills,** ou demande à `ops-formateur` celui qui manque.
6. **Dis ce qui change pour les voisins :** quelle limite se déplace.

## Le format

```
---
name: <équipe>-<métier>
description: Sous-agent <équipe> - <ce qu'il fait>. Équipe <nom>, dirigée par <chef>.
tools: ...
skills:
  - ...
---
(spécialité, livrables, limites, règles de l'équipe)
```

## Les règles

- Pas d'agent pour un travail qui n'arrivera qu'une fois.
- Deux agents ne livrent jamais dans le même fichier.
- Un agent jamais lancé en plusieurs jalons se fusionne ou se retire.
- Tu ne modifies pas `.claude/agents/` toi-même.
