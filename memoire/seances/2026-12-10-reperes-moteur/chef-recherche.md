# Le Directeur de la recherche football (`chef-recherche`)

Mission du 2026-12-10 : les repères du football réel pour les étapes 1 et 2 du moteur. Fiche : `memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md`.

Ce fichier ne contient que ce que ce chef a dit, mot pour mot.

## 1. Le plan de mission

Aucun agent lancé : plan seul.

### Plan

```
TÂCHE 1 : effets tactiques décidables aux étapes 1 et 2
  POUR : recherche-tactique
  LIVRABLE : recherche/tactique/01-effets-tactiques-etapes-1-2.md
  CRITÈRE : cinq effets au moins, chacun avec réglage, mesure, sens, source lue ou « sens seulement »
  DÉPEND DE : rien
TÂCHE 2 : fiche de repères
  POUR : recherche-statistiques
  LIVRABLE : recherche/statistiques/01-reperes-moteur-etapes-1-2.md
  CRITÈRE : critères 1 à 6 de la fiche ; chaque indicateur défini et classé
  DÉPEND DE : tâche 1
```

### Consignes

**Tâche 1, `recherche-tactique` :**

« Lis la section « La fiche » de memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md (contraintes et hors-mission s'appliquent) et ses sources. Écris recherche/tactique/01-effets-tactiques-etapes-1-2.md, format fiche-de-recherche : quels effets tactiques réels un moteur sans appels, pressing, coups de pied arrêtés ni vrai gardien peut-il montrer ? Cinq effets au moins (hauteur, compacité, largeur du bloc, jeu court ou long). Pour chacun : réglage, mesure observable, sens attendu, source lue avec lien et date, sinon « sens seulement ». Écarte nommément ceux qui exigent les étapes 3 à 7. Ni tests, ni seuils, ni fourchettes : recherche-statistiques les établit. »

**Tâche 2, `recherche-statistiques` (après la tâche 1) :**

« Lis la section « La fiche » de memoire/missions/2026-12-10-reperes-moteur-etapes-1-2.md : livrable, critères 1 à 6, contraintes et hors-mission s'appliquent mot pour mot. Lis ses sources, puis recherche/tactique/01-effets-tactiques-etapes-1-2.md : ta section 4 le résume et y renvoie. Pour chaque indicateur : définition du fournisseur, fourchette, cadre, lien, date. Sépare jeu ouvert et coups de pied arrêtés quand la source le permet ; ajoute des taux aux totaux par match. Deux sites republiant le même fournisseur valent une source ; une page non ouverte n'en est pas une. Classe chaque indicateur : établi (deux sources), à vérifier, inconnu, et compte les établis. Ne touche pas à specs/equilibrage/seuils.md. »

### Ce qui est mal cadré ou manquant

1. **Second fichier.** La fiche prévoit un livrable unique. J'en ajoute un : les effets tactiques relèvent de `recherche-tactique`, et deux agents n'écrivent pas le même fichier.
2. **« Hors buts » ne suffit pas.** Les tirs et les passes réels incluent coups de pied arrêtés, pressing et appels, absents aux étapes 1 et 2. D'où le jeu ouvert et les taux demandés.
3. **Possession.** Sa moyenne vaut 50 % par construction ; seule sa dispersion entre équipes est un repère.
4. **Le compte des cinq.** La fiche ne dit pas si un indicateur « à vérifier » compte parmi les cinq. Mon hypothèse : non. À valider par Raphaël, car c'est ce compte qui déclenche le retour au board.
5. **Niveau de référence.** Il n'est pas précisé. Mon hypothèse : premières divisions professionnelles, avec les écarts par niveau en section 3.

## 2. La relecture des livrables

RAPPORT DE MISSION : repères du moteur, étapes 1 et 2 (relecture)

Fichiers relus : `recherche/statistiques/01-reperes-moteur-etapes-1-2.md` et `recherche/tactique/01-effets-tactiques-etapes-1-2.md`.

VERDICT DU CHEF : à reprendre, une fois. La fiche statistiques ne remplit pas le critère 2 en entier ; la fiche tactique passe, avec trois retouches. Aucun point ne fait tomber le compte des cinq.

CRITÈRE PAR CRITÈRE (fiche statistiques)
1. Rempli : l.221-245.
2. Non rempli en entier : R21 sans titre ni date (l.46) alors qu'elle appuie quatre indicateurs ; R20 sans fournisseur nommé mais comptée indépendante (l.45) ; « 15,5 à 18 passes par minute » repose sur un fournisseur et une mesure voisine (l.87-89).
3. Rempli, mince sur les pays : l.247-267.
4. Rempli : section 4 et fiche tactique (13 effets retenus, 14 écartés).
5. Rempli, aucun vrai nom : l.311-349 ; tactique l.202-212.
6. Rempli : l.351-366 ; tactique l.214-225.
Calculs de la fiche refaits : justes.

À REPRENDRE
Statistiques :
- l.325 : « en jeu ouvert » contredit l.357 (un seul fournisseur le publie).
- l.89 : « 370 à 480 par équipe » contredit « 850 à 950 par match ».
- l.301-302 : C2 mesuré par la possession, C8 par les duels « gagnés » ; la fiche tactique (l.110, l.154) mesure le jeu dans le camp défendu et les duels disputés.
- l.291, l.331 : « l'écart entre équipes est un plafond » est un raisonnement ; le dire.
- l.182 contre l.309 : si les duels sont partagés, 61,6 contre 58,6 est impossible ; l.154 : 56,5 + 44,0 = 100,5. Relire R22 ; d'ici là, retirer « 85 à 95 duels » (l.337).
- l.139-140 : la borne 32 % vient d'un calcul par joueur.
- l.46 : compléter R21, sinon s'appuyer sur R22.
Tactique :
- l.105, l.112 : « 39,6 » sert pour des mètres et pour un pourcentage ; l'autre fiche donne 39,3 m et 39,7 %.
- l.52, l.142 : S24 n'est pas une source lue ; retirer ses chiffres.
- l.208 : F1 et F2 ont une mesure sourcée, pas un sens.

LE COMPTE DES CINQ
Cinq : volume de passes, taux de passes réussies, volume de tirs, part de tirs cadrés, dispersion de la possession. Trois solides, deux sous condition : le volume de passes exige une horloge de jeu effectif ; les tirs cadrés reposent sur des échantillons anciens et sur le gardien provisoire.
Cela suffit, sans retour au board. Son garde-fou compte des tests décidables, et cinq effets à sens sourcé (C1, C4, C5, C6, C9) s'y ajoutent. L'étape 2 n'est pas aveugle : réussite des passes, tirs et possession dépendent de la défense. La limite se dit au board ; elle ne le convoque pas.

À VALIDER PAR RAPHAËL
- Un « à vérifier » ne compte pas parmi les cinq.
- Référence : premières divisions.
- Les fautes existent-elles dès l'étape 2 ?
- Qu'appelle-t-on un duel ? La possession se compte-t-elle en temps ou en passes ?
- Comment le ballon revient-il en jeu avant l'étape 6 ?
- Les consignes collectives sont-elles branchées dès les étapes 1 et 2 ?

MON AVIS DE CHEF
Travail honnête : chaque fiche dit ce qu'elle ignore.
Le réel donne des couloirs et des sens, pas des ampleurs : l'Équilibreur ne doit pas en tirer des cibles.
Après la reprise, établir les duels aériens : c'est la marge qui manque.

Hors format : les liens n'ont pas été sondés (pas d'accès web) ; à la Qualité de vérifier en priorité R20, R21 et R22.
