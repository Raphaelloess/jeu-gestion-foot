# Brief v4 : maquettes refaites de zéro (2026-12-15)

Raphaël : « on refait tout, mais garde les idées principales que j'avais en tête, toujours les mêmes équipes, avec le nouveau skill en plus ». Les v1 à v3 (dossiers `.` et `v2/`) servent de **référence de ce qu'il a aimé ou rejeté**, pas de base : repartir d'une feuille blanche pour la mise en page et le dessin.

## Les idées principales de Raphaël (à garder)
1. **Repère : Football Manager 2024**, « beaucoup plus FM24, dans l'organisation et les couleurs » : menu latéral à gauche, barre du haut avec contexte et gros bouton « Continuer » en haut à droite, onglets de sous-menu, tableaux denses, thème sombre. Captures de référence : `/mnt/user-data/uploads/` (4 captures de skin) et le skin décrit dans `v2/BRIEF.md`. Récupérer l'esprit, « à notre sauce », sans rien copier (ni police, ni icônes, ni noms de menus propres à FM).
2. **Couleurs du club** (skin de club) : grenat `#8E1B2E`, or `#F2C14E`, fond très sombre bordeaux (`v2/charte-v2.md`).
3. **Rendu humain** : « ça se voit à 1000 km que c'est fait par l'IA » : ne doit pas faire généré. Il a demandé : police d'écriture, disposition, vraies photos, portraits sobres.
4. **Police** : celle de FM24 (GT America, payante) est remplacée par un équivalent libre : **Archivo** (OFL, version condensée pour les titres). À retenir sauf si l'Art propose mieux et le justifie. Police à empattements en italique pour les mots signés du staff (Source Serif 4).
5. **Les 11 écrans** : Messages (Boîte), Actualités, Fiche joueur, Effectif, Tactique, Entraînement, Recrutement, Transferts, Infos club, Calendrier, Finances. Données d'exemple : US Valbrune, D2, manager Étienne Carvalle, staff Marc Valiot (adjoint), Dr Inès Ferrand (médecin), Paul Dessange (recruteur), présidente Élodie Marchetaux ; effectif de 16 joueurs dans `v2/BRIEF.md`.
6. **Règles fixes du jeu** (CLAUDE.md) : monde fictif ; aucune vérité affichée (ni note globale, ni étoiles, ni valeur marchande, ni jauge de moral) ; jugements en mots ou fourchettes **signés** par un membre du staff ; le seul prix visible est celui d'une offre en négociation ; le moteur produit le résultat.
7. **Images** : vraies photos libres (`v2/photos-libres.md`, fichiers dans `design/photos/`), portraits sobres (`v2/portraits-sobres.md`, option 1), pas de visage de vraie personne.
8. Les guides `v2/typographie-humaine.md` et `v2/disposition-humaine.md` donnent les diagnostics des signes « IA » : un point focal par écran, peu de cadres, pastilles seulement pour les alertes, hiérarchie marquée.

## Le skill
`.claude/skills/ui-ux-pro-max/SKILL.md` (adapté, nos règles priment). Faute d'outil Bash, les agents Art et Conception lisent `v4/recherches-skill.md` (requêtes déjà lancées par le CEO) ; ils peuvent demander d'autres requêtes dans leur rapport (« REQUÊTES SKILL DEMANDÉES »).

## Ce que chacun produit
- **Art et Audio (`art-identite`)** : `v4/direction-visuelle.md` (2 pages) : une identité visuelle repensée de zéro (ton, typographie précise, couleurs et usage de l'or, matières : grain, photos, filets, icônes, boutons, états), sans les automatismes « IA » listés dans les guides v2. Donne des valeurs exactes (px, couleurs, graisses).
- **Conception (`design-interface`)** : `v4/organisation-ecrans.md` (3 pages) : le gabarit général (menu, barre haute, sous-menus) repensé et, pour chacun des 11 écrans, un croquis texte (zones, proportions en %, point focal, contenu avec les données d'exemple).
