---
name: spec-jouable
description: Méthode de l'équipe Conception pour transformer un chapitre du doc de conception en spécification précise, que les développeurs peuvent coder et que Raphaël peut vérifier.
---

# Écrire une spécification jouable

Une spécification transforme un passage du doc de conception en règles assez précises pour être codées sans rien inventer. Elle va dans `specs/<domaine>/NN-sujet.md`.

## Avant d'écrire

1. Lis le ou les chapitres concernés dans `conception/version-independant/`.
2. Regarde dans `specs/` ce qui existe déjà sur les systèmes voisins, pour ne pas le contredire.
3. Note tout ce que le doc ne dit pas. Tu ne combles pas ces trous en silence.

## Le format

```
# <Nom du système>

SOURCE : chapitres et sections du doc
CE QUE LE JOUEUR CHERCHE À FAIRE : une ou deux phrases, du point de vue du joueur

## Règles
R1. Une règle par ligne, numérotée, qu'on peut tester par oui ou non.
R2. ...

## Données
Chaque entité, ses champs, leur type et leur plage de valeurs.
Ce qui est caché au joueur et ce qui lui est montré.

## Ce que le joueur voit
En mots, en fourchettes ou en chiffres selon le niveau d'information choisi.
Qui, dans le staff, signe chaque estimation.

## Ce que font les clubs adverses
Les mêmes règles, appliquées par l'ordinateur : comment il décide.

## Trois exemples chiffrés
Un cas courant, un cas limite, un cas où le joueur se trompe.

## Cas limites
Ce qui se passe quand une valeur manque, vaut zéro ou atteint son maximum.

## Critères d'acceptation
Ce que Raphaël doit pouvoir constater lui-même une fois le système codé.

## Hors périmètre
Ce que cette spécification ne couvre pas, et où cela se trouve.

## À VALIDER PAR RAPHAËL
Les points que le doc ne tranche pas, chacun avec l'option que tu proposes.
```

## Les quatre contrôles avant de rendre

- **Le moteur l'exécute.** Chaque réglage offert au joueur correspond à un mécanisme réel. Un réglage sans effet est supprimé.
- **Aucune vérité affichée.** Pas de note globale, pas de valeur marchande, pas de jauge de moral.
- **Symétrie.** Les clubs adverses suivent la même règle avec la même information imparfaite.
- **Rien d'inventé.** Chaque règle renvoie au doc, ou figure dans « À VALIDER PAR RAPHAËL ».
