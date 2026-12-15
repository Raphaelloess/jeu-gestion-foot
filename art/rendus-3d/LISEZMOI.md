# Rendus 3D précalculés : essai pilote du 2026-12-15

Contenu : `commun.py` (matériaux, formes, ciel, caméra, rendu), `scenes/bureau.py` (bureau du manager), `post.py` (post-traitement unique), `telecharger.py` (ressources Poly Haven CC0, sources notées dans `SOURCES.csv`). Les ressources téléchargées ne sont pas versionnées (`ressources/`, 16 Mo) : `python3 telecharger.py` les refait.

Rendre : `python3 -m venv /tmp/bv && /tmp/bv/bin/pip install bpy` (Blender 5.3 comme module, GPL : outil de fabrication, jamais livré dans le jeu), puis `/tmp/bv/bin/python scenes/bureau.py matin couvert defaite sortie.png brouillon` (≈ 70 s à 1280×720 sur 4 cœurs), puis `python3 post.py sortie.png final.jpg`.

**Verdict de l'audit anti-IA (règle de Raphaël du 15/12) : le bureau pilote est REFUSÉ.** Trois essais : formes trop simples (cylindres, boîtes), murs plats, lumière uniforme, pas de détails d'usage crédibles (le mug, le manteau, le ballon ne se lisent pas), aspect « scène 3D générique ». Les lieux restent donc en 2D (dessin SVG dans la direction C), et aucun autre lieu n'a été rendu en 3D, pour garder une seule direction. Pour réussir la 3D il faudrait de vrais modèles détaillés (scans Poly Haven par objet, plusieurs heures de mise en scène par lieu) : à décider par Raphaël, pas fait.

## 2e essai (2026-12-15, soir) : vrais modèles Poly Haven
Raphaël refuse la 2D et veut de la 3D précalculée. `telecharger_modeles.py` récupère des modèles glTF CC0 (bureau métal, étagère usée, lampe, agrafeuse, réveil, crayons, classeur, ballon usé, boîte, horloge) ; `scenes/bureau2.py` les place (`importer()` dans `commun.py`). Rendu final 1920×1080 : ≈ 8 min sur 4 cœurs ; brouillon 1280×720 : ≈ 80 s.
Constat : les objets modélisés (agrafeuse, réveil, crayons, étagère) sont crédibles ; la pièce reste trop vide (murs plats, un radiateur et une fenêtre faits à la main, peu d'objets, pas de signes de vie). Passer le test anti-IA demande plus de modèles (livres, vêtements, trophées, affiches), de vrais décors par lieu et un travail de lumière. Les lieux sans modèle libre (plots, buts, casiers, tableau blanc) devront être modélisés à la main.
