# Registre des licences

Règle : aucune ressource n'entre dans le jeu sans sa ligne ici. Je ne suis pas juriste : je repère et je documente, je ne rends pas d'avis juridique. Dans le doute, on n'utilise pas.

Colonne « Vérifié le » : date où la page a été lue par l'agent. L'outil de lecture renvoie parfois une copie en cache : la date entre parenthèses est celle de la copie quand l'outil l'a donnée. « Non relu » = pas encore relu à la source.

Les lignes plus anciennes (Inter, Plex, Lucide, etc.) sont dans `conception/maquettes-ecrans/verification-droits.md` et `v2/verification-droits-v2.md` ; elles ne sont pas reprises ici.

## Ressources utilisées par la maquette v5

| Élément | Type | Origine (lien) | Licence | Vente permise | Mention exigée | Vérifié le |
|---|---|---|---|---|---|---|
| Modèles, textures, HDRI Poly Haven (chaque asset à ajouter ligne par ligne au fur et à mesure, voir modèle plus bas) | 3D / image | https://polyhaven.com/license | CC0 | Oui (« any purpose, including commercial work ») | Non (appréciée) ; source notée quand même par règle du projet | 2026-12-15 (copie de l'outil : 2026-12-15 14:48 UTC) |
| Blender (logiciel de rendu) | Outil | https://www.blender.org/about/license/ | GPL (logiciel) ; le contenu créé appartient à l'utilisateur | Oui pour les images produites | Non | 2026-12-15 (date de copie inconnue) |
| Paquet Python `bpy` 5.3.1 | Bibliothèque (outil de fabrication, non livrée) | https://pypi.org/project/bpy/ | GPL-3.0 (champ « License » de la page) | Images rendues : voir point (b). Le paquet lui-même ne doit pas être livré dans le jeu | Non pour les images | 2026-12-15 (copie : 2026-12-14 15:01 UTC) |
| Barlow Condensed | Police | https://raw.githubusercontent.com/google/fonts/main/ofl/barlowcondensed/OFL.txt (dépôt google/fonts) | SIL OFL 1.1, « Copyright 2017 The Barlow Project Authors », pas de nom réservé | Oui, dans un produit vendu | Garder copyright + texte de licence avec les fichiers | 2026-12-15 (copie : 2026-10-29) |
| Source Sans 3 | Police | https://raw.githubusercontent.com/google/fonts/main/ofl/sourcesans3/OFL.txt | SIL OFL 1.1, « Copyright 2010-2020 Adobe », NOM RÉSERVÉ « Source » | Oui, dans un produit vendu | Garder copyright + texte de licence ; ne pas réutiliser le nom « Source » pour une version modifiée | 2026-12-15 (copie : 2026-10-05) |
| Caveat | Police | https://raw.githubusercontent.com/google/fonts/main/ofl/caveat/OFL.txt | SIL OFL 1.1, « Copyright 2014 The Caveat Project Authors », pas de nom réservé | Oui, dans un produit vendu | Garder copyright + texte de licence avec les fichiers | 2026-12-15 (copie : 2026-12-01) |
| FAQ de la licence OFL (règles de redistribution, WOFF2) | Référence | https://openfontlicense.org/ofl-faq/ | — | — | — | 2026-12-15 (copie : 2026-12-15 02:39 UTC) |
| Icônes dessinées à la main par le projet | Image | création du projet | Propriété du projet (à confirmer par écrit : CC0 ou tous droits réservés, choix de Raphaël) | Oui | Non | Aucune source externe à lire ; originalité non contrôlable par recherche |
| Textures SVG générées par code (grain, trame, tampon, café) | Image | création du projet | Propriété du projet | Oui | Non | idem |

## Modèle de ligne à ajouter pour chaque asset Poly Haven réellement utilisé

| Élément | Type | Origine (lien) | Licence | Vente permise | Mention exigée | Vérifié le |
|---|---|---|---|---|---|---|
| (nom de l'asset) | modèle / texture / HDRI | https://polyhaven.com/a/(identifiant) | CC0 | Oui | Non | (date de lecture de la page de l'asset) |

À noter pour chaque asset : auteur affiché par Poly Haven, résolution téléchargée, fichier de scène qui l'utilise. Cette liste n'existe pas encore : les rendus de v5 n'étaient pas livrés au moment de ce contrôle.

## Non utilisables (rappel)

GT America (police de Football Manager 24, commerciale), voir `recherche/index-recherches-web.md`.
