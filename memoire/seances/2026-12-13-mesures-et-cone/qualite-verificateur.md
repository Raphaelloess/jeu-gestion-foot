# Vérification : P12 (mesures de la défense des tirs) et P11 (cône du tir), 2026-12-13

VERDICT : ACCEPTÉ

## Ce que j'ai réellement fait
- Lu la consigne et les deux rapports ; `git status` ; relu le diff de `visionneuse.js` et le début de l'essai Playwright.
- `./simu verifier` : 1171 réussis, 0 en échec.
- `./simu match --graine 42` : empreinte `5bb6.6063.391a` ; bloc « Défense des tirs » : 155 tirs, 0 : 155 ; tirs ouverts 155 sur 155 (100,0 %) ; contrés 1 sur 155 (0,6 %) ; hors surface 0 sur 155.
- `./simu match --graine 18` : empreinte `a665.fcd6.6545` ; 147 tirs, 0 : 146 et 1 : 1 ; ouverts 146 sur 147 (99,3 %) ; contrés 4 (2,7 %) ; hors surface 0.
- `./simu rejouer --graine 42 --sans-ouvrir` : « Identique au journal enregistré : OUI ». Essai `essai-cone-du-tir.js` (Chromium, Playwright) sur les graines 42 et 18 : TOUT EST BON. Case décochée par défaut, calque coupé = rien tracé, triangle tracé une seconde avant le tir, rien une seconde et un pas avant, aucune erreur dans la page. Répartition lue dans la page : graine 42 {0:155}, graine 18 {0:146, 1:1}, comparée tir par tir à un recalcul fait à part depuis le journal.

## Constats
1. Existence : tous les fichiers annoncés sont là (DefenseDesTirs.cs, TestsDeLaDefenseDesTirs.cs, essai-cone-du-tir.js, sections du LISEZMOI).
2. Complétude : trois mesures dans `match` et `lot` ; aucun seuil ajouté (fichier des seuils non modifié) ; calque à cocher, coupé par défaut, triangle en pointillé, contour épais sur les défenseurs de champ, gardien exclu. Écart connu et accepté : la consigne attendait « 146 et 9 » ; le CEO a retenu 155 sur 155 (état du pas d'avant), et le test épingle cette valeur.
3. Fonctionnement : tous les chiffres des rapports sont retrouvés à l'identique.
4. Règles fixes : moteur intact. Les seuls fichiers modifiés sont Commande, Lot, Mesures, Visionneuse (JS), tests, outils, LISEZMOI et la mémoire ; rien dans `src/Match.*`. Les empreintes sont inchangées. Aucune vérité cachée : la page n'utilise que les positions et les événements `tir` déjà reçus, et la légende n'affiche que l'équipe, le numéro, l'issue et le nombre de défenseurs. Aucune note n'est affichée. Pas de vrai nom (Équipe A / B).
5. Vérifiable par Raphaël : commandes à copier et résultat attendu fournis (`./simu match --graine 42`, `./simu rejouer --graine 18`, cocher « Cône du tir »). Je n'ai pas cliqué à la main dans une vraie fenêtre ; l'essai automatique sans fenêtre l'a fait pour moi.

## À reprendre
Rien de bloquant. Points à signaler, sans lien avec le verdict :
- Le thème sombre n'existe pas dans la page (un seul thème). Le contour noir sous blanc compense ; la consigne demandait « clair comme sombre », écart sans conséquence.
- `memoire/seances/2026-12-13-defense-de-l-axe/diagnostic-ceo.md` est modifié (hors de mon périmètre, probablement par le CEO pour corriger « 146 sur 155 »).
- Le tir sans trame d'avant (1 sur 3 958 dans le lot) est exclu des parts, et l'écran le dit.
- Je n'ai pas relancé `./simu lot --matchs 2` (3 911 sur 3 957 annoncés) : non vérifié.
