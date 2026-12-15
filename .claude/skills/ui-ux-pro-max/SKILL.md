---
name: ui-ux-pro-max
description: Base de conseils UI/UX (styles, palettes, polices, règles d'ergonomie, graphiques) adaptée au jeu de gestion de foot de Raphaël. À utiliser par Art et Audio et par la Conception pour dessiner ou relire un écran, avant de produire une maquette.
---

# UI/UX Pro Max, version du projet

Skill public (licence MIT, Next Level Builder, copie de l'original dans `references/skill-original-en.md`), adapté le 2026-12-15 à la demande de Raphaël. Il fournit des **recommandations** à confronter à nos règles : jamais des ordres. En cas de conflit, nos règles gagnent.

## Notre cadre (prime sur toute recommandation du skill)

- Jeu de **bureau**, écran fixe 1440×900 pour les maquettes, souris et clavier. Ignorer tout ce qui concerne le mobile, le tactile, GSAP et les « stacks » (React, Flutter…) : la technologie est décidée dans `technique/plan-technique.md`, pas ici.
- **Aucune vérité affichée** : pas de note globale, d'étoiles, de jauge, de valeur marchande ; jugements en mots ou fourchettes, signés d'un membre du staff. Si une règle du skill pousse vers un score ou une jauge, on ne l'applique pas.
- **Monde fictif** : aucun vrai nom, logo ou visage. Polices et icônes sous licence libre (OFL, ISC, MIT) vérifiées par `business-droits`. Rien d'emprunté à Football Manager (ni police, ni icônes, ni valeurs exactes).
- **Rendu humain** (demande de Raphaël, 2026-12-15) : un point focal par écran, peu de cadres, pastilles seulement pour les alertes, vraies photos libres, portraits sobres. Guides : `conception/maquettes-ecrans/v2/typographie-humaine.md`, `disposition-humaine.md`, `portraits-sobres.md`. Le skill ne doit pas ramener un rendu « générique » (styles à la mode, dégradés partout).
- Tout écrit en français.

## Quand l'utiliser

- Art et Audio (`art-identite`, `art-interface`) : choix de style, palette, paires de polices, états des composants, vérification de contraste.
- Conception (`design-interface`, `design-ux`) : lisibilité, hiérarchie, parcours, accessibilité, relecture d'une maquette.
- Pas pour : la logique du moteur, les chiffres du jeu, le code.

## Comment s'en servir (Python 3, sans installation)

Depuis `.claude/skills/ui-ux-pro-max/` :

```bash
python3 scripts/search.py "<2 à 5 mots>" --domain <domaine>
```

Domaines utiles : `style`, `color`, `typography`, `ux` (141 règles : accessibilité, contraste, navigation, retours), `chart`, `icons`. Une recherche, une intention. Vérifier que le résultat répond bien à un **jeu de gestion de bureau sombre**, sinon reformuler une fois, et sinon dire « rien de fiable » (ne pas inventer). Ne jamais mettre d'information privée du projet dans une requête.

`--design-system` (système complet) : à lancer seulement sur demande du chef, avec `--output-dir conception/maquettes-ecrans/design-system` si l'on veut garder le résultat. Ne jamais utiliser `--force` sans accord de Raphaël. Les fichiers générés ne remplacent ni la charte (`conception/maquettes-ecrans/v2/charte-v2.md`) ni les guides « humain » : ils les complètent.

## Priorités pour nous

1. Accessibilité et lisibilité (contraste 4,5:1, corps ≥ 13 px, rien ne repose sur la couleur seule).
2. Hiérarchie et disposition (voir `disposition-humaine.md`).
3. Typographie et couleur cohérentes avec la charte.
4. États et retours (survol, sélection, désactivé) ; durées d'animation adaptées.
5. Graphiques lisibles, légendes, sans la couleur seule.

## Rapport

Après usage, noter dans ton rapport : les requêtes lancées, ce qui a été retenu, ce qui a été écarté (et pourquoi : règle du projet). Les références détaillées sont dans `references/quick-reference.md` et `references/pro-rules.md` (à lire à la demande).
