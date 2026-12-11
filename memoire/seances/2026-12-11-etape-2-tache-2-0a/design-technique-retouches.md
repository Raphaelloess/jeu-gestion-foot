# design-technique : retouches après la relecture du CTO (rapport rendu, mot pour mot)

**NON LANCÉ, à lancer par le CEO** (je n'ai aucun outil pour exécuter) : `defense.py` retouché et `chute_lobee.py` nouveau. Les valeurs nouvelles sont déduites à la main de la sortie du 2026-12-11.

FAIT : les trois retouches sont écrites.
1. **S29** : B4 `tacle` 40 dans la mise en place, le bloc des valeurs, « situations revues » et `defense.py`. Chance au plus 0,633 (0,693 − 0,6 × 0,10), marge 0,067. Les quatre valeurs en dur de R21 sont devenues des calculs (27,2 écrit 68 × 4 / 10, pour tomber juste).
2. **R57** : précision du 2026-12-11 sous R57. Tant que le ballon est en l'air, on court au point de chute avec le freinage de R8 ; ballon au sol : inchangé. **S35 « gardien, A10 et B4 »** : A10 et B4 se posent et attendent ; duel au pas 29 (ou 30), ballon en (101 ; 0), à 1,42 m, gardien à 2,00 m (avant : (100,63 ; 0), 1,76 m, 2,37 m). Le reste de S35 ne change pas. `defense.py` joue désormais la règle corrigée.
3. **Modèle de données** : sections 4.7, 5, 5.1 (nouvelle), 6.3 (contrat de l'ordre des lignes, qui n'y était pas), 9, 11.

FICHIERS :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/chute_lobee.py` (nouveau)
- `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md`

COMMENT VÉRIFIER, depuis la racine du dépôt :
- `python3 specs/moteur-de-match/calculs/defense.py`
- `python3 specs/moteur-de-match/calculs/chute_lobee.py`

Dernière ligne attendue pour chacun : « RÉSULTAT : aucun écart ». Recopier ensuite leurs lignes « À REPORTER » (S29, S35 gardien, dépassement de l'ancienne règle) dans le bloc des valeurs.

À VALIDER PAR RAPHAËL : rien de nouveau. Le freinage vers le point de chute applique sa réponse au point 21 (arrêt net).

CE QUI RESTE :
- Variante non retenue, pour `design-tactique` : ne freiner que si le joueur estime arriver avant le ballon.
- À surveiller en 2.1c : un point de chute recalculé à chaque pas qui bougerait par arrondi.
- Le contrat de l'ordre des lignes reste à reporter au plan technique (`tech-architecte`).

Rien ne vient de la mémoire utilisateur.

---
Note du CEO : les deux programmes lancés le 2026-12-11 : « RÉSULTAT : aucun écart » chacun, 0 ligne ÉCART ; sorties dans `calculs/defense-sortie.txt` et `calculs/chute_lobee-sortie.txt`. Les valeurs déduites à la main (S29 0,633 ; S35 gardien (101 ; 0), 1,42 m, 2,00 m) sont celles qu'affiche le programme.
