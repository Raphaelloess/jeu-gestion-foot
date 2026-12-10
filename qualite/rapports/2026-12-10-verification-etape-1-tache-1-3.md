# Vérification : étape 1, tâche 1.3, le placement (jeu/, commit ef2d59e)

VERDICT : ACCEPTÉ (avec réserves signalées plus bas, aucune ne bloque)

## Ce que j'ai réellement fait

Tout relancé sous Linux, sans me fier au rapport du développeur. Aucune recherche web.

- `./simu verifier` : 542 sur 542. `./simu match --graine 42` : `2bc9.97be.63b1` ; graine 7 : `9cfa.9147.c61c` ; `./simu lot --matchs 1000` : « 6 sur 6 », anomalies 0. (Le lot ne se lance pas par `match --lot` mais par `lot --matchs 1000`.)
- `immobile` `c437.e914.5f26`, S01 `3c74.2552.d38d`, S02 `2150.96ce.a1a0`, S03 `e3fe.73ad.16b5` : inchangées.
- Les quinze situations du placement jouées deux fois chacune (`--graine 1 --sans-ouvrir`) : empreintes identiques d'un lancer à l'autre et identiques à celles du tableau de `jeu/LISEZMOI.md` (15 sur 15).
- Journaux lus par programme (Python, `/tmp/verif`, hors dépôt) ; recalcul de R21, R23, R24, R25, R26 à partir de `base-442.json` et de `agents.json`.
- `diff` structuré (JSON) de chaque variante contre `base-442.json`.
- Lecture de `src/Match.Agents.Decision/` et de `MoteurAgents.cs` (mise en place).
- Copie jetable dans /tmp (supprimée) : deux altérations, tests relancés.
- Pages ouvertes avec Playwright (`chromium.launch()`, réseau bloqué) : S36, S04, s09-rayon-5.
- Fiche de test suivie étape par étape (sauf GitHub Desktop).
- Noms propres cherchés dans les 15 situations et 13 tactiques ajoutées. `./simu nettoyer` lancé à la fin : « sorties/ vidé : 102.5 Mo libérés (46 fichiers) ».

## Constats

**1. Ce qui ne bouge pas : conforme.** Voir ci-dessus, tout est identique.

**2. Placement contre spécification (valeurs lues dans le journal) : conforme, sauf l'exemple chiffré de S08.**
- S04 : A7 en (u;v) = (37;7) au pas 0 ; (52,75;7) au pas 200 ; (52,75;13,8) au pas 300 (journal : x = -15,50 / 0,25 / 0,25, y = -7,00 / -7,00 / -13,80). Les dix joueurs de champ se décalent de 15,75 m, puis de 6,8 m, tous du même nombre : le bloc glisse en entier. Le journal retarde un peu sur le calcul (par exemple -7,72 au lieu de -7,62 au pas 100) : c'est la physique, pas une erreur.
- Recalcul à la main de deux positions interpolées (R21) depuis `base-442.json` : défenseur 3 de S05, ballon au centre, photos (2,3) et (3,3) : (22 + 37,75)/2 = 29,875, journal 29,87 ; attaquant 10 de S07, photos `avec_ballon` 65 et 83,375 : 65 + 0,5 × 18,375 = 74,1875, journal 74,19. Les dix joueurs de S05, S06, S36 et S07 : écart au calcul de 0,005 m au plus (arrondi du journal).
- S05 : cran 1 contre cran 5 : 20,00 m (3 : 19,87 puis 39,87) ; ligne : 12,00 m (23,87 puis 35,87) ; centraux 29,87, latéraux 32,87 en S36. Conforme.
- S06 : longueur du bloc 36,41 m puis 19,59 m (spécification : 36,4 et 19,6). S07 : écart des latéraux 2 et 5 : 44,80 m puis 67,20 m. Conforme.
- S09 : cran 1, le 10 reste en (12,50 ; 0,00), motif `placement` ; cran 5, il arrive en (12,50 ; -8,00) au pas 30, motif `demarquage` (u = 65, v = 8). Conforme.
- S10 : cran 1, posé au pas 47, vitesse max 2,8 m/s ; cran 5, posé au pas 30, vitesse max 7 m/s ; pas de dépassement. Conforme.
- En-tête (R22, R90) : `ligne_defensive` [2,3,4,5], `meneur_ligne` 2, `ligne_du_milieu` [6,7,8,9] dans S04 à S36. Événement `phase` au pas 1 dans chaque situation, `attaque_placee`, avec l'équipe qui a le ballon (A en S07 à S10, B en S04 à S06 et S36). `bloc.hauteur` n'est plus dans `reglages_tactiques_non_lus`.
- **S08, l'écart déclaré : CONFIRMÉ, et il vient de la spécification, pas de la règle ni du code.** L'exemple écrit « 65 + 0,7 × 7,875 = 70,51 ». R21 donne 65 + 0,7 × 13,125 = 74,1875 (la photo passe de 65 à 83,375 entre deux zones, le ballon est à mi-chemin). Le code donne 74,19 : il applique R21 correctement. 74,1875 − 70,5125 = 3,675 m, soit les +3,68 m annoncés. La fin de S08 est conforme : 59,5 pour 10 et 11 ; jamais au-delà de L à la fin.
- S08, retard de la physique : A10 et A11 dépassent L de 0,14, 0,24, 0,29, 0,30, 0,27, 0,19, 0,09 m aux pas 30 à 36 (sept pas, 0,7 s), puis restent 0,22 m derrière L (au lieu de 0,5) jusqu'au pas 100. Écart signalé par le développeur : exact. Précision que ni la fiche ni LISEZMOI ne disent : **A6 et A9 aussi** dépassent L de 0,30 m (max constaté), pas seulement 10 et 11.

**3. Variantes : conforme.** Chaque variante ne change qu'une valeur (hors le champ `nom`) : compacite-1/5, hauteur-1/5, largeur-1/5, ligne-1/5 : une valeur ; rigueur-6-a-1/5 : une valeur ; rayon-1 : `rayon_liberte` à 1 pour les 10 joueurs de champ dans deux rôles (20 valeurs, une seule consigne) ; rayon-1-le-10-a-5 : idem, sauf le 10 en `attaque_placee` à 5 ; pressing-1 : `effort_pressing` à 1 pour les dix joueurs (rôle défense), comme la spécification de S05, S06, S36 le demande.

**4. « Le moteur produit le résultat » : conforme, avec une nuance à connaître.** `Match.Agents.Decision` ne référence que `Noyau` et `Match.Agents.Etat` (pas la Physique). `Decider` rend uniquement une `Intention` (un `Deplacement` avec cible, allure, motif). Il ne reçoit qu'une photo en lecture seule : il n'écrit aucune position. Les tests d'architecture surveillent ce module. Nuance : la mise en place (`MoteurAgents.PoserSurLesPhotos`, `MoteurAgents.cs` ligne 206) écrit `j.X`, `j.Y` des joueurs « sur leur photo » avant le pas 0 à partir de `PositionsVisees` de la Décision, donc sans passer par la physique. C'est le code du moteur, pas de la Décision, et cela correspond à la règle « posés d'office au pas 0 » de la spécification : je ne le tiens pas pour un écart.

**5. Les tests savent échouer : oui.** Copie jetable : `bloc.hauteur` de `base-442-hauteur-5.json` mis de 5 à 4 : l'empreinte de `s05-hauteur-5` passe de `42ed.ba76.7565` à `e8c2.ce0d.4115` ; `verifier` : 540 sur 542, deux rouges (R23 S05 : « attendu 4288 cm, obtenu 3787 cm » ; R29). Puis `placement.allure_base` de 0,7 à 0,5 dans `agents.json` : empreinte de `s10-rigueur-5` `977d.6ef9.41c2` (au lieu de `4318.3693.f874`) ; `verifier` : quatre rouges (R28 S10 : « Attendu 0.7, obtenu 0.5 », pas d'arrivée 47 → -1 et 30 → 31). Les deux altérations étaient faites dans la copie ; l'empreinte de `s07-largeur-5` restait `8c9a.4b1c.1227` comme attendu (réglage non concerné).

**6. Pages : conforme, sans erreur.** Aucune erreur de page, aucune erreur de console, aucune requête échouée, bloc d'erreur masqué, dans les trois pages.
- S36 : onze ronds bleus, un carré jaune au centre ; sous le terrain « Ligne défensive Équipe A : n° 2, 3, 4, 5 ; meneur : n° 2. » ; cases « Zones » et « Ligne défensive » ; coché, le trait orange relie 2-3-4-5, anneau orange épais sur le 2, limites des zones en jaune plus deux traits orange pointillés (limites de relance).
- S04 : en lecture ×4 puis lecture au curseur, pastille 7 : pas 0 (-15,50 ; -7,00), pas 100 (-7,72 ; -7,00), pas 200 (0,25 ; -7,00), pas 300 (0,25 ; -13,80), identique au journal.
- s09-rayon-5 : pastille 10 : (12,50 ; 0,00) puis (12,50 ; -8,00), « Motif : demarquage », identique au journal.
- S36, pastille 3 : (-22,63 ; -6,00) = journal.

**7. Fiche de test : les dix étapes donnent le « Tu dois voir » écrit** (empreintes, phrase de la ligne défensive, 20 m, 67,2 m, 8 m, `demarquage`, arrivée du 6 au pas 30, `sorties/ vidé :`). Pas essayé : GitHub Desktop (consigne). Remarques sur la fiche, à ne pas confondre avec des erreurs de calcul :
- Étape 4 : « un double anneau entoure le 2 » : à l'écran, l'anneau du 2 est épais et orange ; le double anneau est bien dessiné dans le code (anneau de ligne et anneau de meneur), mais à ×1 on voit surtout un gros anneau. Le 3 porte en plus un anneau bleu clair (pastille désignée par défaut), que la fiche ne mentionne pas.
- Étapes 5 et 8 : la pastille à regarder est déjà désignée à l'ouverture (7 en S04, 10 en S09) ; la fiche dit « clique sur le 10 » pour l'étape 8 : un clic sur une pastille déjà désignée la **désélectionne** (« Aucune pastille désignée »). Raphaël doit seulement la lire, pas cliquer. C'est le point qui peut le piéger.
- Défauts connus : « les attaquants bleus » en S08 : aussi les milieux 6 et 9 (voir plus haut). LISEZMOI dit « un demi-mètre devant la ligne jaune » et la fiche « 30 cm derrière la ligne adverse » : deux formulations opposées pour deux moments différents (arrivée à 0,5 m en deçà de la ligne ; dépassement de 0,3 m pendant 0,7 s). À harmoniser.

**8. Règles fixes : conforme.** Aucun vrai nom de club, de joueur ou de compétition dans les 28 fichiers ajoutés de `jeu/donnees/` (mots à majuscule extraits et relus : Ballon, Coche, Distance, Entre, Les, Sommet, Sous, Terrain, Tout, Écart). Moteur factice et jeu solo : pas touchés. Erreurs en français : celles que j'ai provoquées (copie jetable) le sont.

## À reprendre

Rien ne bloque l'acceptation. À corriger par leur auteur (point 1 pour la spécification, les autres pour la Technique) :
1. `specs/moteur-de-match/01-etapes-1-2.md`, S08 : écrire 65 + 0,7 × 13,125 = 74,19 (et non 70,51 avec 7,875). Les pas où la ligne adverse atteint l'attaquant changent aussi (début du recul vers le pas 28, non 47). À faire par l'auteur de la spécification, pas par moi.
2. `jeu/LISEZMOI.md`, section « s04 à s10, s36 » et fiche de test : dire que A6 et A9 reculent aussi en S08 ; unifier « devant / derrière la ligne ».
3. Fiche de test, étapes 5 et 8 : dire que la pastille est déjà désignée et qu'il ne faut pas cliquer dessus.
4. `jeu/LISEZMOI.md`, « Ce qui n'a jamais été essayé » : ajouter que les 15 situations du placement n'ont été vues que sous Linux (Chromium), jamais sur Mac ni dans Safari.

## Non vérifiable ou non vérifié

- Le Mac et Safari. Le jugement « naturel » de Raphaël (bloc qui glisse, démarquage).
- La phase `relance` et son hystérésis (R18, 35 m ± 2 m) : aucune des quinze situations ne met le ballon dans cette zone ; je n'ai lu que les tests automatiques (passent), pas de situation de contrôle (S14 relève d'une tâche suivante).
- Les mesures de R27 (ouvertures des huit candidats) : le journal ne porte que le résultat final (12,50 ; -8,00), pas les ouvertures.
- Page de S09-rayon-1, S05, S06, S07, S08, S10 : lues par le journal, pas ouvertes dans un navigateur.
