---
name: textes-du-jeu
description: Méthode de l'équipe Conception pour écrire les textes du jeu en gabarits à variables, avec assez de variantes pour ne pas se répéter.
---

# Écrire les textes du jeu

Les textes du jeu sont des gabarits : des phrases avec des variables, que le jeu remplit. Aucun texte n'est généré par une IA pendant la partie. Les gabarits vont dans `specs/textes/NN-sujet.md`.

## Le format d'un gabarit

```
## <Situation>   (exemple : rapport d'un recruteur après trois matchs observés)

QUI PARLE : le rôle, et son tempérament s'il compte
QUAND : ce qui déclenche ce texte
VARIABLES : {joueur}, {poste}, {qualite_1}, {doute}, ...
NIVEAU D'INFORMATION : ce que le texte a le droit de révéler

Variante 1 : ...
Variante 2 : ...
Variante 3 : ...
```

## Les règles

- **Au moins trois variantes** par situation courante, cinq si elle revient chaque semaine.
- **Une voix par rôle.** Un recruteur prudent n'écrit pas comme un agent pressé. Décris la voix une fois, tiens-la.
- **Jamais de chiffre caché.** Un texte ne dit pas plus que ce que le niveau d'information autorise. En mode « mots », on écrit « rapide », pas « 16 en vitesse ».
- **L'incertitude se lit.** « Je l'ai vu deux fois, je ne m'engage pas » vaut mieux qu'un avis net sur une connaissance mince.
- **Les accords tiennent.** Vérifie chaque variante avec un nom masculin, un nom féminin, un pluriel et un nom qui commence par une voyelle.
- **Court.** Un message de la boîte de réception se lit en dix secondes.
- **Aucun vrai nom**, même dans un exemple : applique le skill `noms-fictifs`.

## Avant de rendre

Remplis chaque variante avec deux jeux de variables différents et relis à voix haute. Une phrase qui sonne faux une fois sonnera faux mille fois.
