# chef-cto : relecture de 2.2a1, de la correction de verifier et de 2.2a2 ; consigne 2.2b (recopiée mot pour mot par le CEO ; lancé sur Opus)

RELECTURE CTO : 2.2a1, correction de `verifier`, 2.2a2

1. AVIS
- 2.2a1 : acceptée. Je suis d'accord avec les réserves de la Qualité.
- Correction de `verifier` : acceptée. J'ai relu `CommandeVerifier.cs` : la commande ne supprime que dans le dossier temporaire de l'utilisateur, et rien d'autre. La vraie cause reste dans `Depot.cs` : le ménage dépend de ProcessExit, qui ne se déclenche pas. À confier à `tech-outils`, sans bloquer.
- 2.2a2 : acceptée sous réserve du contrôle de la Qualité.

2. Les trois changements hors rôle : acceptés tous les trois.
- Les motifs : seuls les trois de R75 et R76 sont ouverts, la règle R89 est respectée.
- Le motif dans la photo : mon plan (point 2) le supposait déjà là, à tort. L'erreur vient de moi.
- La durée de course : un seul exemplaire, dans État. C'est le même schéma que celui prévu pour 2.3c. Les 49 situations inchangées prouvent que le résultat est identique.

3. S26 : on accepte la nouvelle suite. Le constat de la spécification tient. `design-technique` corrige la ligne de T12 : « Inchangé jusqu'au coup franc. La suite change. »

4. SOU-C4a : on ne règle rien maintenant. Le changement de signe est un vrai déplacement, pas du bruit : les défenseurs qui sortent ouvrent l'espace entre les lignes. Le marquage (R78), ajouté en 2.2b, est censé le refermer (C4, l. 914). On remesure dans le rapport de 2.2b. Si le test est encore rouge sur 1 000 matchs, il passe au cycle de l'étape 2 (`design-equilibrage`). Pour information dès maintenant à `qualite-simulation`.

5. Les deux points « À valider par Raphaël »
- Le tireur : c'est déjà le point 36 de la spécification (« personne ne sort sur le joueur qui va faire la remise »). Raphaël le voit dans sa fiche, il n'y a pas de nouvelle question.
- La désignation obéie : point technique, décidé par moi (plan, point 6). Ce n'est pas pour lui.

6. Avant 2.2b, dans l'ordre
- (a) La Qualité accepte 2.2a2.
- (b) `design-technique` :
  - remplacer « 0,27 au plus » par la vraie borne, dans S29 (l. 1152) et aussi dans S31 (l. 1158) ;
  - corriger la ligne S26 de T12 ;
  - relancer `defense.py`.
- (c) Raphaël passe sa fiche de 2.2a sur son Mac. C'est la seule vérification sur Mac. Il la passe avant de lancer 2.2b : une correction de 2.2a faite après mélangerait les empreintes.
- (d) S14 sur 200 graines : ne bloque pas. On le compte maintenant pour avoir une référence, puis encore après 2.2b.

---

CONSIGNE 2.2b (mot pour mot)

« Tâche 2.2b : la ligne s'aligne, on marque, on couvre (R77, R78, R79). Contexte : jeu de gestion de foot solo ; le moteur produit le résultat ; Raphaël ne lit pas le code et vérifie par des commandes ; tout en français.

Lis : la ligne 2.2b du plan et sa ligne dans « Ce que chaque tâche lit » ; R77, R78, R79 et leurs précisions (`specs/moteur-de-match/01-etapes-1-2.md`, l. 788-799) ; R29 ; les mises en place de S36, S37, S38 (l. 1172-1176) ; les valeurs du programme pour S37 et S38 (l. 1212-1213) ; l'exemple 3, point 4 (l. 1788) ; le tableau T12 (l. 1256 et suivantes) ; `specs/moteur-de-match/calculs/defense-sortie.txt`, sections S36 à S38.

Construis, dans Match.Agents.Décision :
- R77 : chaque membre de la ligne vise le u visé du meneur ; motif `alignement` ;
- R78 : le marquage, pour l'équipe sans ballon seulement ; k = `marquage.part_base` × (1 + s(serrage_marquage)) ; seule la composante v change pour un membre de la ligne ; motif `marquage` ;
- R79 : la couverture par le partenaire le plus proche de T0 ; seule la composante v change pour un membre de la ligne ; motif `couverture` ;
- l'ordre de R29 ; le motif est celui de la dernière correction qui a réellement déplacé la cible ;
- ballon mort : R77 et R78 s'appliquent, R79 non.

Dans Match.Agents.État, et seulement là : `alignement`, `marquage` et `couverture` deviennent des motifs acceptés (`ListeDActions`, `ControleDesActions`), comme en 2.2a2.

Dans `donnees/` :
- les situations `s37-serrage-1`, `s37-serrage-5`, `s38` ;
- deux tactiques : `serrage_marquage` au cran 1, puis au cran 5, pour A7 ;
- la description de `s36.json`, récrite selon sa mise en place.

Valeurs à viser, graine 1 :
- s36 : les numéros 2, 3, 4, 5 à u = 32,875. Le 2 porte le motif `placement`, les trois autres `alignement`.
- s37-serrage-1 : A7 reste en (40 ; 0).
- s37-serrage-5 : A7 posé en (37,01 ; 2,27) au pas 16, motif `marquage`.
- s38 : A7 posé en (43 ; 0) au pas 14, motif `cadrage` ; A8 posé en (40 ; −5) au pas 18, motif `couverture`.
- s06-compacite-1 et s06-compacite-5 : 32,5 m et 17,5 m entre le joueur de champ le plus haut et le plus bas.
- Test sans fichier de situation : l'exemple 3, ligne à 47,99 au cran 1 et à 53,51 au cran 5.

Si une valeur s'écarte de plus de 0,01 ou d'un pas : ne règle rien, arrête-toi et rapporte.

Tests :
- s36, s37-serrage-5 et s38 échouent chacune si l'on retire sa règle ;
- ordre de R29 : un membre de la ligne décalé par le marquage porte `marquage` ;
- deux joueurs peuvent marquer le même adversaire ;
- ballon mort : aucune couverture.

Empreintes :
- Ont le droit de changer : la graine 42, `empreintes-agents.json`, les situations où l'équipe sans ballon a une ligne qui décide ou un adversaire à marquer.
- Ne changent pas : le moteur factice `2bc9.97be.63b1`, `mathematiques.json`, le tableau du lot factice.
- Donne les 63 situations, empreinte avant (celles de 2.2a2) et après, avec une raison pour chaque changement et la mention « constat inchangé » ou le nouveau constat.
- Si un constat que T12 déclare inchangé change, arrête-toi.

`reglages_moteur_non_lus` perd exactement ces quatre noms, et passe de 36 à 32 : `marquage.rayon`, `marquage.distance`, `marquage.part_base`, `defense.part_couverture`. Recopie le chemin de `serrage_marquage` tel que l'en-tête l'écrit.

Ne fais pas :
- R80 à R86, aucun tacle, aucun dribble ;
- `s30-pressing-5`, S31 à S35 ;
- aucune modification de R75 ou R76 ;
- rien dans `specs/` ni dans `technique/`.

Critère :
- `./simu verifier` : N sur N, N au moins 965 ;
- `./simu match --graine 42`, deux fois : la même empreinte ;
- `./simu lot --matchs 100` : « anomalies techniques : 0 » ;
- `jeu/sorties/` vidé ; aucun paquet nouveau.

Lance chaque exemple affiché.

Rapport, 250 mots, plus :
- le tableau des empreintes ;
- les 14 lignes du lot, avant et après, sans rien régler, et une phrase sur SOU-C4a ;
- tout fichier touché hors de Match.Agents.Décision, avec sa raison ;
- un bloc « COMMENT VÉRIFIER » pour Raphaël. »

Je n'ai lancé personne. Rien ne vient de la mémoire utilisateur.
