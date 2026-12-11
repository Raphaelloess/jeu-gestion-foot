# design-technique : reprises avant 2.2a (rapport rendu, mot pour mot)

**NON LANCÉ, À LANCER PAR LE CEO** (je n'ai aucun outil pour exécuter) :
```
python3 specs/moteur-de-match/calculs/chute_lobee.py
python3 specs/moteur-de-match/calculs/defense.py
```
Les deux doivent finir par « RÉSULTAT : aucun écart ». Un ÉCART me revient. Refaire ensuite les deux fichiers `-sortie.txt`.

FAIT : les sept reprises sont écrites dans la spécification et le modèle de données ; `chute_lobee.py` a une section 4 (ancienne règle, « toujours freiner », variante).

1. Variante sous R57, « proposée le 2026-12-11, en attente de Raphaël » : attendre si temps d'accès de R57 ≤ vol restant (égalité : il attend), sinon attaquer. Choix refait dans trois cas seulement.
   - S35 : inchangée.
   - `R53_Centre`, A9 à 6 m : 1,58 s contre 1,37 s, il attaque, `recue` (calcul à la main).
   - `s14-longue`, `s28` : attendu, non calculé ; contrôle par les empreintes de 2.1b écrit pour 2.1d.
2. « Écart connu » retiré (R68, tableau, note).
3. Trois choix de 2.1 écrits. `defense.py` compte bien l'élimination borne comprise (lu, pas lancé).
4. R51 : part de course du gardien nommée.
5. S39 : erreur de phrase. C'est une manœuvre sur le match 42, pas un fichier.
6. 11,5 s est juste. A10 va se poser en (52,5 ; 9,15), 45,43 m avec freinage : 115 pas, compté à la main. Une ligne de contrôle ajoutée à `defense.py`.
7. Réaction du gardien : `gardien_provisoire.niveau` / 100, soit 0,3 s. Aucun réglage créé.

FICHIERS :
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md`
- `/home/user/jeu-gestion-foot/specs/modele-de-donnees.md`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/chute_lobee.py`
- `/home/user/jeu-gestion-foot/specs/moteur-de-match/calculs/defense.py`

COMMENT VÉRIFIER : lire la note en tête de la spécification (tableau des sept reprises).

À VALIDER PAR RAPHAËL : la question A ou B du CTO. Rien d'autre.

CE QUI RESTE : pour `design-tactique`, une zone étroite près de l'égalité (tableau « de 1 à 10 m » du programme) ; marge possible, non ajoutée. Rien ne vient de la mémoire utilisateur.

---
Note du CEO : les deux programmes lancés le 2026-12-11 : « RÉSULTAT : aucun écart », 0 ligne ÉCART ; sorties refaites. Le calcul confirme la main : centre de `R53_Centre`, A9 à 6 m, variante : contrôle au pas 18 (comme avant 2.1c) ; toujours freiner : aucun contrôle en 40 pas.
