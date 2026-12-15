# Passation : maquettes des écrans de gestion (fil du 2026-12-15)

Fil d'origine : « Maquetter les écrans de gestion » (cmsg_01589mcmAyxjvnLSdK8P179N9kzFmurqK1aZrDGyVNqdTx). Branche : `claude/project-thread-zjjn1c` (aucune PR ouverte, rien fusionné dans main).

## Où on en est

- **Maquette navigable** dans `maquette/` (HTML/CSS/JS sans framework, s'ouvre en double-cliquant `index.html`). 7 écrans, données fictives cohérentes (US Valbrune, D2). Vérifiée : 0 erreur console à 3 tailles, 192 contrôles de données.
- **Artefact publié** : https://claude.ai/artifact/415NNbr4Dh7XPK54RSsVHB (slug `184e1bb0-387c-40cd-8706-fb3c062e8fba`, version `1797369104-840a`). Republier avec `publish_files` (faire `list_files` d'abord, puis `base_version`). Assemblage : `maquette/outils/assembler.py`.
- **Décors 3D précalculés** : pipeline Blender (`bpy`, venv `/tmp/bv`, à réinstaller si besoin) dans `art/rendus-3d/` (LISEZMOI.md, SOURCES.csv, tout CC0 Poly Haven). 10 images dans `maquette/lieux/images/`, une seule retouche commune (bichromie, trame, grain). `bpy` est un outil de fabrication : il ne doit jamais être livré avec le jeu.
- Documents v5 : `conception/maquettes-ecrans/v5/` (brief, direction artistique, rendus 3D, lieux et écrans, droits, audit de l'Avocat du diable, compte rendu).
- Documents v6 : `conception/maquettes-ecrans/v6/questions-art.md` et `questions-conception.md`.

## Ses retours du soir (21 h 16)

Raphaël rejette l'habillage des menus v5 (papier, scotch, tampons : « on dirait des jeux d'enquête »). Il veut :
- des **menus de jeu vidéo modernes**, qui restent proches de **Football Manager** (et F1 Manager, jeux de gestion en général) ;
- que les **images 3D soient bien visibles** (sinon pas d'immersion) : aujourd'hui elles sont cachées derrière des panneaux opaques ;
- la **3D précalculée pour l'instant**, la vraie 3D plus tard (pas de changement) ;
- que les équipes lui posent leurs questions pour ne pas perdre de temps.
Rappel : c'est un jeu de menus, jamais un monde où l'on se balade.

## Les 8 questions posées (réponses : AUCUNE reçue à ce jour)

Format de réponse attendu : « 1A, 2C ». Ma recommandation entre parenthèses.
1. Décor 3D derrière les menus : A plein écran, panneaux sombres pleins avec grandes fenêtres / B panneaux sombres un peu transparents / C réglable, A par défaut (**C**).
2. Navigation : A menu à gauche façon FM, sous-onglets en haut / B barre en haut façon F1 Manager / C les deux (**A**).
3. Sombre ou clair : A sombre / B clair / C sombre par défaut + réglage (**C**).
4. Densité : A dense comme FM / B moyenne / C aérée (**B**).
5. Couleur forte : A change avec le club / B fixe / C fixe + bandeau aux couleurs du club (**C**).
6. Forme des panneaux : A carrés / B coin coupé style F1 / C arrondis (**A**, avec un détail en biais sur les titres).
7. Police : A sportive étroite pour les titres + neutre pour les tableaux / B une seule neutre / C large technique (**A**).
8. Références : A il envoie 2 à 5 captures FM / F1 Manager avec une phrase / B on lui propose 2 à 3 directions (**A**).

## Prochaines étapes (une fois ses réponses reçues)

1. Art et Audio (`art-identite`, `art-interface`) + Conception (`design-interface`, `design-ux`) écrivent la direction des menus ; le CEO lance pour eux les requêtes du skill `ui-ux-pro-max` (ils n'ont pas Bash).
2. `tech-dev-interface` refait les menus dans `maquette/` : décor 3D bien visible, panneaux qui laissent voir l'image.
3. Vérifier (`maquette/outils/verifier.js`, `coherence.js`), audit anti-IA (Avocat du diable), revue des droits (Business), republier l'artefact, journal + mémoire, commit en français.

## Règles à garder

- Le travail est fait par les équipes désignées (Art et Audio, Conception, Business, Avocat du diable), jamais par le CEO seul.
- Monde fictif ; **aucune vérité affichée** (pas de note globale, valeur marchande, jauge de moral ; seul prix visible : une offre en négociation).
- Rien de Football Manager copié (marques, polices, icônes, couleurs exactes) ; polices, icônes et photos libres de droits, source notée, vérifiées par `business-droits`.
- Pas de 3D temps réel pour l'instant. Anti-IA : pas de dégradés violet/bleu, verre dépoli, néon, cartes identiques arrondies, émojis en icônes, faux visages. Texte ≥ 14 px, tout au clavier, animations légères et coupables.
- Ne rien supprimer sur son compte qui touche son jeu Undercover.

## Points ouverts / à reporter dans la mémoire

- Rien encore écrit dans `memoire/journal/` ni `questions-ouvertes.md` pour la 3D (v6) et la refonte des menus.
- Licences à confirmer : nom « Valbrune » (proche d'un domaine viticole réel), polices OFL, icônes, `bpy`/GPL, API Poly Haven (4 questions pour un juriste, fichier `business/droits/questions-pour-un-juriste.md` pas encore créé).
- Variantes de rendu manquantes (soir, nuit, gel), pas de silhouettes de joueurs.
- Les commits précédents portent peut-être un identifiant de session erroné dans leur pied de message (sans conséquence).

## ARRÊT des maquettes (2026-12-15, 23 h 25) : mise à jour de la passation
- Raphaël met les maquettes en pause : « ressemble beaucoup trop à une interface générée par IA, ce n'est pas la priorité et ça me fait dépenser beaucoup de tokens, on réessaiera le moment venu ». Ne rien relancer tant qu'il ne le redemande pas.
- État figé : maquette v7 (copie fidèle de l'apparence FM24, sans images 3D) sur la branche `claude/project-thread-gawji4`, artefact https://claude.ai/artifact/415NNbr4Dh7XPK54RSsVHB (version v7). Aucune PR ouverte. Les 8 questions de la v6 sont obsolètes : réponses dans `conception/maquettes-ecrans/v6/decisions-raphael.md`.
- Leçon : deux refontes complètes (v6 puis v7) en une soirée ont coûté cher sans satisfaire. Avant de reprendre, faire valider la direction sur une seule capture d'écran, pas sur une maquette entière.
