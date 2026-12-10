# chef-cto : relecture des tâches 1.2a et 1.2b (2026-12-10)

Mission : `memoire/missions/2026-12-10-etape-1-taches-1-2.md`. Rendu au CEO, recopié mot pour mot.

**1. AVIS** : oui sous réserve. L'écart (a) vient de la règle et se corrige en une ligne de code, mais S10 et S32 (tâche 1.3) en dépendent.

**2. DÉCISIONS**

- **(a) Cause : la règle, pas le code.** `PhysiqueDuPas.cs` (l. 161-202) applique R8 et le point 21 à la lettre, dans l'ordre de R8 (vitesse, puis position).
  - Le plafond racine(2 × a × d) est une formule de temps continu. Par pas de 0,1 s, s'arrêter depuis la vitesse w demande w²/(2a) + w × 0,05 m. L'excédent à 7 m/s est de 0,35 m : c'est le dépassement mesuré (34 cm), et 42 cm pour la variante 90.
  - Même origine pour 6,82 m : 6,12 m en 17 pas, plus 0,70 m au pas 18. Le 6,1 de la spécification est la formule continue.
  - À demander à `design-technique` : récrire le point 21 en pas discrets (piste : w²/(2a) + w × 0,05 ≤ d), recalculer S01, S10, S32. Raphaël valide, puis `tech-moteur-physique` applique.
- **(b)** Accepté : 0,29 m est l'échantillonnage au dixième de seconde. `design-technique` précise « sommet lu sur les trames ». S03 (b) se rejoue en 1.4a.
- **(c)** `absent`, blocage par la ligne (l. 198-199), arrêt sur sortie, `S01`/`s01` : acceptés. `tech-architecte` inscrit `absent` au plan. Motif `placement` sur cible imposée : `design-technique` tranche le nom. Je n'ai pas lu `Match.Agents.Etat` ni `Match.Agents`.
- **(d)** Accepté après coup, empreintes intactes. Désormais, tout module hors ligne du plan s'annonce avant.
- **(e)** R15 passe en 1.4a. `tech-architecte` ajoute au plan, avant 1.4a, le moyen de dire « sans freinage » dans le déplacement.
- **(f)** « 11 joueurs » : à corriger par `tech-affichage-match`. Calque de valeur : repris quand le journal porte `sens`. Jeu effectif et clic : acceptés, `design-technique` confirme. `donnees-details` : non lu, pas d'avis.

**3. REPRISES AVANT 1.3**

1. `design-technique` : point 21 discret et valeurs recalculées, validés par Raphaël.
2. `tech-moteur-physique` : l'appliquer, avec un test « ne dépasse jamais la cible, n'en repart pas » et les nouvelles empreintes S01.
3. `tech-affichage-match` : nombre réel de joueurs.

**4. À TRANCHER PAR LA CONCEPTION**

- Les cinq curseurs « équipe en possession » : où ils sont lus.
- P10 (phase de départ entre 33 et 37 m, événement `phase`) et P14 (forme de `reglages_tactiques_non_lus`), s'ils sont encore ouverts.
- Le motif d'une cible imposée.

**5. CONSIGNE 1.3 (`tech-moteur-ia`)**

« Tâche 1.3 du plan 0.4 (`technique/plan-technique.md`, ligne 1.3, qui fait foi) : possession et phase (R17, R18), zones (R20), photos interpolées et placement (R21 à R29), ligne défensive, meneur et ligne du milieu dans l'en-tête (R22, R90). Source : `specs/moteur-de-match/01-etapes-1-2.md`, point 21 repris. Module : `Match.Agents.Décision` seulement ; tout autre fichier s'annonce avant d'être touché. Ne modifie pas `PhysiqueDuPas.cs`. Une cible imposée par la situation garde la priorité sur la Décision. Écris les situations de placement (dont S10, S32, S36) dans `donnees/situations/`, en deux variantes quand la ligne compare deux réglages. Ne doivent pas bouger : les 489 tests, les empreintes factices, `immobile`, S01 à S03 après reprise. Critère : `./simu situation S36 --graine 1` affiche la ligne défensive ; deux variantes donnent l'écart annoncé ; `bloc.hauteur` quitte `reglages_tactiques_non_lus`. Rapport : valeurs mesurées contre valeurs annoncées, écarts chiffrés, ce qui n'a pas été essayé. »

Fichiers lus : `/home/user/jeu-gestion-foot/jeu/src/Match.Agents.Physique/PhysiqueDuPas.cs`, `/home/user/jeu-gestion-foot/specs/moteur-de-match/01-etapes-1-2.md` (R8, l. 229-231), `/home/user/jeu-gestion-foot/technique/plan-technique.md` (l. 790-792), les deux rapports.
