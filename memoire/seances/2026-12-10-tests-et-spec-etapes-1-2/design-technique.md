# design-technique

FAIT : la spécification des étapes 1 et 2 est relue en entier, avec la liste des tests et le plan technique 0.3. Verdict : à préciser (quinze points de règle, six manques pour les tests). La note est en tête de la spécification ; le modèle de données est créé.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (note en tête, aucune règle retouchée)
- /home/user/jeu-gestion-foot/specs/modele-de-donnees.md (créé)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-technique.md (cette trace)

COMMENT VÉRIFIER : lire la note « RELECTURE TECHNIQUE ». On doit y voir le verdict, P1 à P15 avec la question à poser, les trois exemples refaits, et le tableau de concordance : 23 lignes, 17 « oui », 6 « non ». Dans le modèle de données, la section 10 donne trois contrôles à la lecture. Rien n'est lançable.

À VALIDER PAR RAPHAËL : rien de nouveau. Je n'ai répondu à aucun point de la spécification ni de la liste des tests.

CE QUI RESTE :
- Les réponses de `design-tactique` à P1–P15 et T1 : un quatrième lancement, hors plan. Les plus lourds : le sens des angles (les exemples 1 et 2 contredisent la notation ; lue à la lettre, l'étape 5 de l'exemple 2 donne un but, pas un arrêt) ; la place des joueurs au pas 0 ; les 39 situations sans coordonnées (S18 et S19, refaites à la main, ne donnent pas ce qu'elles annoncent). Hors ce point, les trois exemples sont justes.
- Manques de l'Équilibreur : tous confirmés. Nuance : la `trame` du plan porte déjà les positions ; les tests `EXE` dépendent du gardien absent de l'en-tête, pas de la demande 3.
- Pour la Technique : le champ `type` de `duel` et `remise_en_jeu` heurte le `type` des lignes du journal ; gardien, ligne défensive et `valeur.*` absents du journal.
- Pour l'Équilibreur : une passe est `recue` même si le partenaire rate son contrôle (R60) ; la séquence de `SOU-C6c` serait comptée deux fois sur une remise.
- Valeurs : 179, complètes ; deux allures manquent (R66, R68) ; quatre nombres en dur.
- Périmètre : aucune règle ne vise un score ; R57 (interception dès l'étape 1) est à la frontière, sans marque.
- Non fait : dix situations recalculées sur 39.
- Mémoire : non consultée.
