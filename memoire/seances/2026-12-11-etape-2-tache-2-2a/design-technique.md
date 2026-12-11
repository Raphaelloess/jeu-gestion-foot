# design-technique : retouches après 2.2a (rapport rendu, mot pour mot ; lancé sur Opus)

FAIT : j'ai remplacé « 0,27 au plus » par la vraie borne. S29 : 0,291 (désignation du pas 16, porteur vu à 0,46 m). S31 : 0,224 (pas 11, porteur vu à 3,78 m). J'ai calculé les deux à la main à partir de `defense-sortie.txt` ; S29 tombe sur la mesure du code. Dans T12, S26 a maintenant sa propre ligne (« Inchangé jusqu'au coup franc. La suite change »). J'ai aussi corrigé S22 (seul A10 sort), S24 (« lignes inchangées » était faux) et S27, et ajouté à S14 ce que 2.2a2 a mesuré.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (S29, S31, T12)
- /home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py (deux contrôles, en-tête)

COMMENT VÉRIFIER : non lancé, à lancer par le CEO : `python3 specs/moteur-de-match/calculs/defense.py > specs/moteur-de-match/calculs/defense-sortie.txt`. On doit voir deux lignes CONFORME, « 0,291 » (pas 16) et « 0,224 » (pas 11), puis « RÉSULTAT : aucun écart ».

À VALIDER PAR RAPHAËL : rien.

CE QUI RESTE : S14, recompter sur 200 graines (Qualité).
---
Note du CEO : lancé, résultat ci-dessous.
RÉSULTAT : aucun écart
