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

## Après la reprise

FAIT : `specs/modele-de-donnees.md` dit maintenant la même chose que la spécification reprise. Le paragraphe « Après la reprise » est ajouté à ma note, en tête de la spécification. Verdict : à préciser, de peu.

FICHIERS :
- /home/user/jeu-gestion-foot/specs/modele-de-donnees.md
- /home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md (note en tête seulement, aucune règle retouchée)
- /home/user/jeu-gestion-foot/memoire/seances/2026-12-10-tests-et-spec-etapes-1-2/design-technique.md

COMMENT VÉRIFIER : dans la spécification, chercher « APRÈS LA REPRISE » : un tableau de 21 lignes (11 « levé », 10 « levé sous réserve », aucun « non levé »), puis le verdict. Dans le modèle, section 10 : quatre contrôles à la lecture (183 valeurs ; `tir.` : 22 ; `sorte` et `vise_but` en 6.4). Rien n'est lançable.

À VALIDER PAR RAPHAËL : rien de nouveau de ma part. Le modèle marque les quatre points ajoutés par l'auteur (20 à 23).

CE QUI RESTE :
- Quatre phrases de `design-tactique` : le tireur du coup d'envoi au pas 0 (R65) ; la ligne `phase` en fin de période (R18 contre R66) ; le motif après R26 ; le pas d'écriture d'un tir qui ne coupe jamais le plan du but (R54). Plus les noms des trois clés de `carte_de_valeur`.
- Technique : le plan 0.3 ne porte aucune des demandes 12 à 17 ; `gardien` aurait deux types (oui ou non dans l'équipe, numéro dans l'en-tête).
- Équilibreur : `NSO-C8` et `NSO-C10` lisaient `type` ; `tir` a quatre issues. Liste des tests non relue.
- Limite de ma relecture : exemples 1 et 2 et 13 situations sur 42 refaits, justes ; 29 lues sans recalcul, dont S14, S22, S32.
- Le freinage de R8 est une règle ajoutée par l'auteur hors de mes points : complète, non jugée.
- Écart à la consigne : le tableau fait 21 lignes, plus que « quinze lignes » ; le texte autour en fait sept.
- Mémoire : non consultée.
