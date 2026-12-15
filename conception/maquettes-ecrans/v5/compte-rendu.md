# Compte rendu v5 : maquette navigable « on se déplace dans le club » (2026-12-15)

Maquette : `maquette/index.html` (double-clic, aucune installation) ; version en ligne : https://claude.ai/artifact/415NNbr4Dh7XPK54RSsVHB (un seul fichier, `maquette/outils/assembler.py`). Parcours de 3 minutes et touches : `maquette/LISEZMOI.md`.

## Ce qui a été fait
7 lieux/écrans (Messages/bureau, Effectif/vestiaire, Entraînement/terrain, Recrutement/cellule, Fiche joueur, Causerie, Banc/tablette) ; couche système unique ; ambiances (jour/nuit, soleil/pluie/gel, victoire/défaite) ; « Continuer » ; données séparées (`maquette/donnees/`) ; 0 erreur console à 1920×1080, 1366×768, 2560×1440 ; 192 contrôles de cohérence des données, 0 écart. Équipes : Art et Audio (directions, rendus), Conception (lieux, données), Business (droits), Avocat du diable (audit), Technique (construction, 2 tours).

## Rendus 3D : essayés, refusés
Blender (bpy 5.3) + ressources Poly Haven CC0, 3 essais sur le bureau : « scène 3D générique » (formes simples, murs plats). Selon la règle de Raphaël, retour à la 2D pour tous les lieux (une seule direction). Scripts gardés : `art/rendus-3d/` (LISEZMOI, SOURCES.csv).

## Audit anti-IA
`audit-avocat-du-diable.md` : 2 bloquants (chiffres sur 20, score écrit d'avance), données contradictoires, lieux illisibles, match illisible. Corrigés au 2e tour : tous les points P1 à P4, lieux P5 (planchette réduite, nuit sombre, carte et photos, vestiaire, objets), « Chiffres » supprimé, noms sur le terrain, alerte pointée, fil du match.
Restent : décor de l'effectif non refait ; contraste mesuré seulement sur l'effectif ; noms adverses visibles au survol souris seulement ; libellé de l'alerte du banc chevauche un nom ; panneau Ambiance ouvert sur certaines captures ; messages et causerie encore proches d'un client mail / formulaire ; même papier crème et même signature Caveat partout ; pas de machine à écrire pour les rapports.

## Vrais assets pour passer au jeu (par écran)
- Messages (bureau) : illustration du bureau et de la vue sur les terrains (matin, après-midi, soir, pluie, défaite), textures de papier, tampons ; sons : bureau, pluie sur la vitre, mug, papier.
- Effectif (vestiaire) : illustration du vestiaire (à refaire), portraits illustrés des 16 joueurs, maillots ; ambiance vestiaire.
- Entraînement (terrain) : illustrations de terrain par météo et heure, silhouettes animées (cycle de course), plots, buts ; sons : crampons, sifflet, pluie, vent.
- Recrutement (cellule) : carte illustrée du monde fictif, photos/portraits des joueurs observés, rapports tapés (police machine à écrire à licence libre) ; sons : machine, papier.
- Fiche joueur : portraits illustrés, écussons de clubs fictifs ; Causerie : vestiaire illustré, sons de groupe.
- Banc : vrai affichage du moteur de match 2D à la place du script, sons de stade (public, sifflets, ballon), tablette de l'analyste.
- Transverse : set d'icônes dessiné sur mesure (licence nette), écusson, polices à licence confirmée.

## Écarts avec le doc de conception et décisions à prendre (Raphaël)
1. Ch. 25 prévoit des « chiffres exacts » facultatifs ; la maquette les a retirés (brief : pas de note sur 20). Garder ou non ?
2. La géographie du club (bureau, salle vidéo, cellule, couloir) n'est pas dans le doc (ch. 17) : proposition de la Conception.
3. Météo à 4 états (Dégagé, Couvert, Pluie, Gel) ; le doc dit « trois ou quatre » sans les nommer. Aucun effet de la météo sur l'entraînement dans le doc.
4. « Continuer » bloqué tant qu'une décision attend (le doc ne le dit pas). Groupes d'entraînement et 5 tons de causerie inventés. Salaire non affiché.
5. Portraits : silhouettes tramées sans visage, au lieu des « vraies photos » choisies en v3-v4 (le brief v5 interdit les fausses photos). À confirmer.
6. Direction : presse sportive en trame (papier/encre) ; abandon de l'or et du grenat sombre de v4. Police Barlow Condensed / Source Sans 3 / Caveat (OFL).
7. Droits (Business, ORANGE) : Valbrune ressemble à un domaine viticole réel ; noms proches de réels (Plaine-Haute, Cap-Rouge, Brétigne, Hrabal, Armorie) non tranchés ; bpy (GPL) jamais livré dans le jeu ; licence des icônes à choisir ; 4 questions pour un juriste (`verification-droits-v5.md`).
8. Changements de données : adversaire AS Verchamp (plus de Saint-Aubry), journée 17, Escarpit renommé Eskildsen, mission de repérage fixée au mardi 22 décembre (inventé), « cinq matchs en quatre semaines ».

## Mise à jour du soir (v6) : retour à la 3D précalculée, à la demande de Raphaël
Raphaël refuse la 2D (« ça me plaît pas ») : les lieux passent en 3D précalculée avec de VRAIS modèles Poly Haven CC0 (sources : `art/rendus-3d/SOURCES.csv`). 10 images 1920×1080 dans `maquette/lieux/images/` (bureau ×2, terrain ×3, vestiaire casiers, causerie, cellule, banc ×2), même post-traitement unique (`post.py`), scripts et rendu refaisables (`art/rendus-3d/LISEZMOI.md`, `rendre.py`). Le décor reste derrière : feuilles et menus gardent le premier plan (règle de Raphaël : c'est un jeu de menus). Le dessin SVG sert de repli ; la pluie est un calque animé. Tests : TOUT PASSE, 0 erreur console aux 3 tailles.
Limites : une seule image par moment/météo pour la plupart des lieux (repli par voile CSS) ; pas de rendu du soir ni de la nuit ; plots, buts, casiers, tableau modélisés à la main (simples) ; pas de silhouettes de joueurs ; le bureau garde un mur plat. Vraie 3D temps réel : non commencée.
