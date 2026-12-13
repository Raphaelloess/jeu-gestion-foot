# Consigne du CEO : mesures de la défense (P12) et cône de tir dans la visionneuse (P11), 2026-12-13

Décision du board du 13, validée par Raphaël (`memoire/decisions/2026-12-13-methode-etape-2.md`, P11 et P12) : avant le principe « protéger l'axe », on doit pouvoir **mesurer** et **voir** si des défenseurs se placent entre le tireur et le but. Les chiffres sont notés, jamais visés. **Aucun changement du moteur** : empreintes graine 42 `5bb6.6063.391a` et graine 18 `a665.fcd6.6545` identiques, `./simu verifier` tout vert (1 163 aujourd'hui).

Point de départ : `specs/moteur-de-match/calculs/tirs_du_match.py` (lecture du journal par le CEO, à reprendre en C#) et le diagnostic `memoire/seances/2026-12-13-defense-de-l-axe/diagnostic-ceo.md` (match 42 : 146 tirs sur 155 sans défenseur de champ dans le triangle tireur-poteaux). Repères réels : `recherche/tactique/04-proteger-l-axe.md` et `recherche/statistiques/01-reperes-moteur-etapes-1-2.md`.

## Partie 1, `tech-outils` (P12) : trois mesures de plus
Dans `jeu/src/Mesures/Catalogue.cs` (où sont déjà buts, tirs, tirs cadrés, distance des tirs), lues dans le journal :
1. **Défenseurs dans le triangle de tir** : pour chaque tir, le nombre d'adversaires de champ dans le triangle tireur-poteaux, à l'état du pas d'avant le tir ; la part des tirs sans aucun (« tirs ouverts »).
2. **Tirs contrés** (issue `contre`) : nombre et part des tirs.
3. **Tirs pris hors de la surface** : part.
Les afficher dans le résumé de `./simu match` (quelques lignes) et dans le lot, **sans seuil** dans le fichier des seuils (signal, pas test). Un test qui compare les trois mesures sur le match 42 au calcul de `tirs_du_match.py` (attendu : 146 tirs à 0, 9 à 1 ; 1 contré ; 0 hors surface). L'écart marqueur-marqué est laissé de côté : le moteur n'écrit pas qui marque qui.

## Partie 2, `tech-affichage-match` (P11) : le cône du tir
Dans la visionneuse HTML (`./simu rejouer`), un **calque à cocher**, coupé par défaut : au moment de chaque tir, et pendant une seconde avant, le triangle tireur-poteaux est dessiné ; les défenseurs de champ qui s'y trouvent ont un contour épais. Le sens passe par la forme (contour épais, triangle en pointillé), pas par la seule couleur, et reste lisible en clair comme en sombre. C'est un outil de diagnostic : aucune note, aucun chiffre caché affiché. N'utiliser que ce que la page reçoit déjà (positions, événements de tir) ; si une donnée manque, le dire au lieu d'ajouter un champ au journal.

## Cadre commun
Branche `claude/project-thread-fb1d4u`, déjà prise ; ni commit ni push (le CEO s'en charge). Les deux parties touchent des fichiers différents : ne touche pas à ceux de l'autre. Skill `code-verifiable` : Raphaël ne code pas.

## Rendu
Chacun écrit son rapport final mot pour mot dans `memoire/seances/2026-12-13-mesures-et-cone/<ton-nom>.md`, puis le rend au CEO en 15 lignes au plus : ce qui a changé, comment Raphaël le vérifie (commande, ce qu'il voit), tests, empreintes.
