# Contenu des écrans (v8) : index et règles communes

Structure : `arbre-des-menus.md`. Détail écran par écran : un fichier par rubrique dans `rubriques/`.

| Fichier | Rubriques |
|---|---|
| `rubriques/00-barre-haute-reglages-aide.md` | 0 |
| `rubriques/01-vue-d-ensemble-et-boite.md` | 1, 2 |
| `rubriques/02-effectif-dynamique-fiches.md` | 3, 4, 17 |
| `rubriques/03-tactique.md` | 5 |
| `rubriques/04-entrainement-staff-medical-jeunes.md` | 6, 7, 8, 9 |
| `rubriques/05-recrutement-transferts.md` | 10, 11 |
| `rubriques/06-calendrier-competitions-statistiques.md` | 12, 13, 14 |
| `rubriques/07-club.md` | 15 |
| `rubriques/08-jour-de-match.md` | 16 |
| `rubriques/09-hors-partie.md` | 19 |

## Règles communes (valent pour tous les écrans, non répétées ensuite)

| Règle | Détail |
|---|---|
| Signature | Toute estimation affiche « qui » (nom, fonction) et « quand » (date). Dans les tableaux, initiales avec infobulle : M.V. adjoint (Marc Valiot), I.F. médecin (Dr Inès Ferrand), P.D. recruteur (Paul Dessange), Y.M. analyste (Yaëlle Morin), E.M. présidente (Élodie Marchetaux). Noms de l'exemple US Valbrune (v7). |
| Trois niveaux | Mots (défaut) · Fourchettes (« entre 12 et 14 », attributs, durées de blessure) · Chiffres exacts (« 13, estimation de M. Valiot »). Les faits (âge, minutes, buts, dates, score) sont toujours exacts. |
| Information absente | Mot « pas observé » (jamais de zéro). Information ancienne : mention « connaissance ancienne, à actualiser » (la connaissance vieillit, ch. 11). Un petit échantillon est dit : « échantillon trop mince » (ch. 29). |
| Alertes | Seulement pour Blessé, Fatigué, À surveiller, Décision, Urgent. Pas de pastille sur tout le monde. |
| Délégation | Les écrans délégables (entraînement, composition, amicaux, contrats des jeunes, presse, couches tactiques) portent le bandeau « Confié à [nom] · Changer » ; l'effet de la délégation est toujours montré (« Marc Valiot soumettra la composition demain matin »). |
| Prix | Aucun prix sur une fiche joueur, une liste ou un rapport. Seul prix visible : offre en négociation (11.3) et offre reçue (11.4). Voir questions 4 à 6. |
| Ref à jauges | Les images de Raphaël montrent jauges, barres, étoiles, pourcentages, « valeur estimée », « estimation interne », notes. Chacune est remplacée par un mot signé (tableau de conversion en fin de fichier). |
| Moments | Chaque écran indique « Quand » : toujours accessible, ou apparaît dans une condition (fenêtre de transferts ouverte, jour de match, événement). |
| Clavier | Tout est atteignable au clavier (ch. 25) ; raccourcis listés en 0.5.4 ; ordre de tabulation visible. |

## Conversion des éléments « vérité affichée » des images de référence

| Dans l'image | Remplacé par |
|---|---|
| ref-05 jauge « Familiarité » et « Cohésion » | Familiarité : un mot par famille (rien, à peine, partielle, bonne, acquise), signé M.V. (5.11). Cohésion : supprimée (jauge cachée, ch. 14) ; remplacée par les signes du vestiaire (4.1). |
| ref-06 « Charge 77 % », barres volume/intensité/récupération | Mot (légère, normale, élevée, excessive) signé M.V. ; phrase de l'adjoint. Pas de pourcentage. |
| ref-06 étoiles d'infrastructure | « Niveau 3 sur 5 » (fait du jeu, ch. 17) + phrase signée. |
| ref-06 barres « Bilan de l'entraînement » | Phrases signées par coach (6.6). |
| ref-07 points de niveau + « Suivi / Rapport » | Niveau de connaissance en mots (inconnu, signalé, aperçu, suivi, connu, intime) (ch. 11). |
| ref-07 « Valeur estimée 4 à 7 M€ », « Salaire env. 42 k€/mois », « Faisabilité » (barres) | Retirés de la fiche. Faisabilité : phrase signée P.D. (« ils vendront peut-être, le joueur ne dit pas non »). Salaire : question 3. |
| ref-08 « Estimation interne 7-11 M€ », « Prix demandé 12-14 M€ », barre « Appréciation » | Prix demandé : la dernière demande réelle du club vendeur (une offre en négociation). Estimation : question 4. Appréciation : phrase signée de l'adjoint. |
| ref-04 / v7 notes de match | Mots de forme signés. |

## Conventions de lecture des fichiers de rubrique

Pour chaque onglet : **But** (la question du joueur), puis un tableau où chaque ligne est un écran ou une sous-vue, avec les colonnes :
**Panneaux et données** (en mots) · **Actions** (boutons, filtres, tris) · **Écrans liés** · **Quand**.
« À spécifier » : le doc ne donne pas la donnée ; rien n'est inventé.
