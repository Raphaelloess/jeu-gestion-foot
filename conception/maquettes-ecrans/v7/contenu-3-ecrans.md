# Contenu des 3 écrans de référence (v7)

Références : `v6/references-raphael-21-dec/ref-01.jpg` (Vue d'ensemble), `ref-03.jpg` (Effectif), `ref-04.jpg` (Fiche joueur).
Même disposition, polices, couleurs et format que les images : seul le contenu change.
Sources : `maquette/donnees/` (club, staff, joueurs, messages, calendrier, meteo). Date du jeu : mardi 15 déc. 2026, matin.
Signatures : M.V. = Marc Valiot (adjoint), I.F. = Dr Inès Ferrand (médecin), P.D. = Paul Dessange (recruteur), Y.M. = Yaëlle Morin (analyste), E.M. = Élodie Marchetaux (présidente).
Marque **[À VALIDER]** : donnée absente des fichiers, proposée ici.

## Éléments communs (barre haute et menu gauche, les 3 écrans)

| Zone | Contenu |
|---|---|
| Logo + titre | écusson grenat et or (fictif) ; « US VALBRUNE » ; « Saison 2026/27 » |
| Barre | flèches précédent/suivant ; recherche « Rechercher un joueur, un club, une compétition… » ; boîte de messages, badge **5** (5 non lus : ids 1 à 5) ; staff ; aide ; réglages |
| Date | « Mar. 15 déc. 2026 » / « Matin (09:00) » |
| Bouton | « CONTINUER » (rouge) |
| Menu gauche | Vue d'ensemble · Boîte de réception (5) · Effectif · Dynamique · Tactique · Entraînement · Staff — Recrutement · Transferts — Calendrier · Compétitions · Statistiques · Club. L'entrée de l'écran en cours est surlignée. |

---

## Écran 01 : Vue d'ensemble

Titre « Vue d'ensemble ». Sous-onglets : **Accueil** (actif) · Mon profil · Mon contrat · Promesses · Relations · Historique.

### Panneau 1 : Prochain match (grand, haut gauche)

| Élément | Valeur |
|---|---|
| Libellé | PROCHAIN MATCH, « Division 2, 17e journée » |
| Gauche | écusson US Valbrune, « US VALBRUNE » |
| Droite | écusson AS Verchamp (fictif), « AS VERCHAMP » |
| Lieu | Stade Marc-Aurel (à domicile) |
| Date, heure | Sam. 19 déc. 2026, 15:00 |
| Météo | « Gel le matin, dégagé l'après-midi, 7 °C » |

### Panneau 2 : Prochains matchs (haut droite, flèche vers Calendrier)

Colonnes : date, D/E (domicile/extérieur), écusson, adversaire, compétition. La première ligne est surlignée.

| Date | D/E | Adversaire | Comp. |
|---|---|---|---|
| 19/12 | D | vs AS Verchamp | D2 |
| 26/12 | E | vs Mont-Clair | D2 |
| 30/12 | D | vs Cap-Rouge | D2 |
| 02/01 | E | vs Plaine-Haute | D2 |
| 09/01 | D | vs Brétigne | D2 |

### Panneau 3 : Classement, Division 2 (milieu gauche)

Colonnes : # · Club · J · G · N · P · Diff · Pts. Ligne US Valbrune surlignée. Les points viennent de `club.js`. **[À VALIDER]** : J, G, N, P et Diff sont déduits ou inventés (16 matchs joués, 3 pts par victoire, cohérents avec la série V N V D D). À ajouter à `club.js`.

| # | Club | J | G | N | P | Diff | Pts |
|---|---|---|---|---|---|---|---|
| 1 | Plaine-Haute | 16 | 10 | 6 | 0 | +14 | 36 |
| 2 | Mont-Clair | 16 | 10 | 4 | 2 | +11 | 34 |
| 3 | **US Valbrune** | 16 | 9 | 5 | 2 | +7 | 32 |
| 4 | Cap-Rouge | 16 | 8 | 6 | 2 | +5 | 30 |
| 5 | AS Verchamp | 16 | 8 | 4 | 4 | +3 | 28 |
| 6 | Brétigne | 16 | 7 | 6 | 3 | +1 | 27 |
| 7 | Lorvane | 16 | 7 | 5 | 4 | 0 | 26 |
| 8 | Haut-Val | 16 | 6 | 6 | 4 | −3 | 24 |
| 9 | Fontclair | 16 | 6 | 4 | 6 | −6 | 22 |

### Panneau 4 : Boîte de réception (5) (milieu centre)

Les 5 messages non lus, du plus récent au plus ancien. Point rouge = non lu. Chaque ligne : expéditeur, fonction, objet, heure. Clic : ouvre le message.

| Expéditeur | Fonction | Objet | Heure |
|---|---|---|---|
| G. Tessaro | agent de R. Chauvet | Rémi, et un petit mot entre amis | 09:03 |
| P. Dessange | Recrutement | Velasco (CA Rivasol) : mon rapport après la quatrième vue | 08:30 |
| É. Marchetaux | Présidente | Samedi, Verchamp : j'attends votre position | 08:12 |
| Dr I. Ferrand | Médecin | Point médical du mardi 15 décembre | 07:55 |
| M. Valiot | Adjoint | Valcourt : je le ménagerais samedi | 07:40 |

### Panneau 5 : Situation du club (milieu droite) **[À VALIDER : tout le panneau]**

Mots seulement, chaque ligne signée.

| Ligne | Texte | Signé |
|---|---|---|
| Billetterie | Sous pression après deux défaites | E.M. |
| Mercato | Un ailier droit recherché | P.D. |
| Pelouse | À surveiller | M.V. |
| Infirmerie | 1 blessé | I.F. |
| Centre de formation | Réputé, deux jeunes à suivre | M.V. |

### Panneau 6 : Objectifs du conseil (droite) **[À VALIDER : aucun objectif défini dans les données]**

Cases sans coche : aucun objectif n'est acquis.

| Case | Texte |
|---|---|
| ☐ | Terminer dans la première moitié du tableau |
| ☐ | Faire progresser les jeunes du centre de formation |

### Panneau 7 : Forme (5 derniers matchs) (bas gauche)

Pastilles lues de gauche (14 nov.) à droite (12 déc.) : **V · N · V · D · D**. Légende : Cap-Rouge (ext.) V 3–1, Haut-Val N 1–1, Fontclair V 2–0, Lorvane D 0–1, Brétigne D 1–2.

### Panneau 8 : Informations clés (bas centre)

| Gauche | Valeur | Droite | Valeur |
|---|---|---|---|
| Effectif | 16 joueurs | Tactique principale | **[À VALIDER : aucune formation dans les données]** |
| Âge moyen | 25,6 ans | Buts marqués (5 derniers matchs) | 7 |
| Blessés / indisponibles | 1 (Saint-Aubry) | Buts encaissés (5 derniers matchs) | 5 |

### Retiré ou remplacé sur l'écran 01

| Dans l'image | Décision | Raison |
|---|---|---|
| Noms réels (clubs, compétitions, « Ligue 1 », « Coupe nationale ») | remplacés par nos clubs et « Division 2 » | monde fictif |
| « Masse salariale 78 % du budget », « Finances : Saines » | retirés | chiffre financier non défini ; remplacés par la ligne Billetterie signée |
| « Infrastructures : Bonnes », « Centre de formation » sans auteur | remplacés par Pelouse et Centre de formation signés | aucune vérité sans signature |
| Moyennes « 1,75 / match », « 1,00 / match » | retirées | statistique dérivée non prévue |
| Objectif « se maintenir en Ligue 1 » déjà coché | remplacé, sans coche | rien n'est acquis à l'avance |
| Expéditeurs de messages (J. Ferrand, L. Garnier, S. Delmas) | remplacés par notre staff | cohérence des données |

---

## Écran 03 : Effectif

Titre « Effectif ». Sous-onglets : **Vue d'ensemble** (actif) · Équipe première · Équipe réserve · U19 · Prêts · Rapports d'effectif. **[À VALIDER]** : le contenu de Réserve et U19 n'est pas rédigé (écran vide proposé).

### Panneau 1 : Bandeau de synthèse (haut gauche)

| Bloc | Valeur |
|---|---|
| Équipe première | 16 joueurs |
| Âge moyen | 25,6 ans |
| Fin de contrat (≤ 1 an) | 4 joueurs (Eskildsen, Maury, Valcourt, Lemoine) |
| Indisponibles | 1 joueur (Saint-Aubry, blessé) |

### Panneau 2 : Filtres

Listes déroulantes : Tous les joueurs · Poste · Statut · Nationalité · Contrat ; bouton vue en liste ; bouton recherche.

### Panneau 3 : Tableau des joueurs (centre gauche)

Colonnes : case · N° · Joueur · Poste · Âge · Nat. · Statut · Condition (I.F.) · Fin de contrat · Remarques (staff). Tri par défaut : par poste. Ligne surlignée : n° 14 Valcourt. Pastille d'alerte seulement pour Blessé, Fatigué, À surveiller. La nationalité s'écrit en mots, sans drapeau.

| N° | Joueur | Poste | Âge | Nat. | Statut | Condition | Fin de contrat | Remarque (signée) |
|---|---|---|---|---|---|---|---|---|
| 1 | Lucien Barral | Gardien | 31 | Armoricain | Titulaire | Frais | juin 2028 | Rassure sa défense, relance courte soignée. (M.V.) |
| 16 | Nils Eskildsen | Gardien | 20 | Norvaldais | Remplaçant | Frais | juin 2027 | Réflexes francs, pas encore prêt pour un match à enjeu. (M.V.) |
| 4 | Yanis Colombet | Déf. central | 28 | Armoricain | Titulaire, capitaine | Frais | juin 2029 | Capitaine naturel, parle à tout le monde. (M.V.) |
| 5 | Gilbert Maury | Déf. central | 33 | Armoricain | Titulaire | Fatigué (pastille) | juin 2027 | Lit bien le jeu, mais les jambes ne suivent plus après 70 minutes. (M.V.) |
| 15 | Matteo Aubanel | Déf. central | 21 | Armoricain | Prêté | Frais | prêté jusqu'en juin 2027 | Prêté, de bonnes nouvelles de son entraîneur. (M.V.) |
| 2 | Hugo Delvaux | Latéral droit | 24 | Armoricain | Titulaire | Frais | juin 2028 | Fiable, monte moins qu'avant. (M.V.) |
| 3 | Mathis Roquelaure | Latéral gauche | 19 | Armoricain | Titulaire, jeune à suivre | Frais | juin 2030 | Très vif, oublie parfois de revenir. (M.V.) |
| 6 | Luka Tavernier | Milieu défensif | 27 | Armoricain | Titulaire | Fatigué (pastille) | juin 2028 | Bon bloqueur, peut dépanner dans l'axe de la défense. (M.V.) |
| 8 | Baptiste Orsini | Milieu central | 25 | Castelmarais | Titulaire | Frais | juin 2029 | Passe sans trembler, tient mieux le ballon que le duel. (M.V.) |
| 14 | Noé Valcourt | Milieu central | 30 | Armoricain | Remplaçant utile | À surveiller, charge (pastille) | juin 2027 | A mal repris, à ménager samedi. (M.V.) |
| 17 | Gaspard Lemoine | Milieu central | 34 | Armoricain | Remplaçant | Récidive possible (pastille) | juin 2027 (derniers mois) | Expérimenté, le mollet revient régulièrement. (I.F.) |
| 10 | Rémi Chauvet | Milieu offensif | 22 | Armoricain | Titulaire | Frais | juin 2030 | Voit le jeu avant les autres, souffre quand on le presse fort. (M.V.) |
| 7 | Léo Saint-Aubry | Ailier droit | 26 | Armoricain | Blessé | Blessé, retour dans 3 à 5 semaines (pastille) | juin 2028 | Absent, reprise légère dans deux semaines environ. (I.F.) |
| 11 | Karim Belmont | Ailier gauche | 23 | Armoricain | Titulaire | Frais | juin 2029 | Court beaucoup, se décide trop tard devant le but. (M.V.) |
| 9 | Anselme Rivoire | Avant-centre | 29 | Armoricain | Titulaire | Frais | juin 2028 | Gagne ses duels aériens, se perd quand le bloc remonte. (M.V.) |
| 19 | Jules Pradier | Avant-centre | 18 | Armoricain | Jeune à suivre | Frais | juin 2031 | Progresse vite, manque de minutes pour confirmer. (M.V.) |

### Panneau 4 : Joueur sélectionné, Noé Valcourt (droite)

Sous-onglets : **Résumé** · Rapports · Parcours · Contrat · Historique.

| Zone | Contenu |
|---|---|
| En-tête | portrait sobre ; « 14. Noé Valcourt » ; « Milieu central » ; « Armoricain · 30 ans » ; écusson |
| Postes (terrain) | trois points sur le schéma : Milieu central, Milieu défensif, Milieu offensif |
| Aisance aux postes (remplace « Rôles possibles ») | Milieu central : à l'aise · Milieu défensif : correct · Milieu offensif : gêné (M.V.) |
| Synthèse des rapports | 15 déc. 2026, **M. Valiot**, adjoint : « Il fléchit après l'heure de jeu depuis trois semaines. Je le mettrais sur le banc samedi et je le garderais pour la seconde période. » |
| | 15 déc. 2026, **Dr I. Ferrand**, médecin : « Pas de blessure. Charge cumulée élevée. Séance allégée recommandée mercredi. » |
| | 14 déc. 2026, **Y. Morin**, analyste : « Nous avons perdu la plupart de nos ballons dans notre propre tiers, surtout sur la relance de Maury vers Valcourt. Un seul match : à lire avec prudence. » |
| Bas : Contrat | « Jusqu'en juin 2027 » |
| Bas : Statut | « Remplaçant utile » (M.V.) ; « Équipe première » |
| Bas : Disponibilité | « Apte, à surveiller (charge) » (I.F.), pastille |

### Retiré ou remplacé sur l'écran 03

| Dans l'image | Décision | Raison |
|---|---|---|
| Colonne **Salaire** et bandeau « Salaire mensuel 287 000 € » | retirés | `joueurs.js` : aucun salaire affiché. **[À VALIDER]** : peut-être à rouvrir si le doc le prévoit (chiffre exact, niveau 3) |
| Pastille de couleur devant chaque nom | remplacée par une pastille d'alerte seulement (Blessé, Fatigué, À surveiller) | une pastille sur tous les joueurs fait office de jauge |
| Drapeaux, nationalités réelles | mots fictifs, sans drapeau | monde fictif |
| « Très haut potentiel. Déjà fiable. » | remplacé par des remarques de fait, signées | potentiel interdit |
| « Rôles possibles » (cases à choix) | remplacé par « Aisance aux postes » en mots | donnée existante dans `joueurs.js` |
| Dates de naissance | omises | absentes des données |
| Colonne « Statut » seule | complétée par « Condition », signée I.F. | information médicale signée |
| Remarques sans auteur | initiales ajoutées | chaque estimation est signée |

---

## Écran 04 : Fiche joueur (Noé Valcourt)

Titre « 14. Noé Valcourt », sous-titre « Milieu central, US Valbrune ». Flèches précédent/suivant (joueur) et menu « Actions ». Sous-onglets : **Résumé** (actif) · Rapports · Parcours · Stats · Contrat · Développement · Historique. L'onglet « Comparaison » est retiré (voir plus bas).

### Panneau 1 : Bandeau d'identité (haut)

| Bloc | Contenu |
|---|---|
| Identité | grand « 14 » ; portrait sobre ; « Armoricain » ; « 30 ans » ; « 1,81 m, 76 kg (mesuré) » ; « Droitier » |
| Sous contrat | « Sous contrat avec l'US Valbrune, jusqu'en juin 2027 » ; Statut : Remplaçant utile (M.V.) ; Groupe : Équipe première |
| Appréciation générale | « Milieu central qui lit les temps de passe et rassure la défense. A mal repris : cinq matchs en quatre semaines, il fléchit après l'heure de jeu. À ménager samedi. » Signé : M. Valiot, adjoint |
| Disponibilité | « Aucune blessure » ; « Charge cumulée élevée » (pastille À surveiller). Signé : Dr I. Ferrand |

### Panneau 2 : Profil de jeu (milieu gauche)

| Élément | Contenu |
|---|---|
| Terrain | trois points : central, défensif, offensif |
| Poste naturel | Milieu central |
| Autres postes | Milieu défensif (correct) · Milieu offensif (gêné), M.V. |

### Panneau 3 : Rapports du staff (milieu centre)

Filtres : Tous (3) · Staff technique (2) · Médical (1). Chaque rapport : portrait, nom, fonction, date, citation. Les 3 rapports sont ceux de l'écran 03 (M. Valiot, Dr I. Ferrand, Y. Morin).

### Panneau 4 : Points forts / Points à améliorer (milieu droite)

| Points forts (+) | Signé |
|---|---|
| Lit les temps de passe | M.V. |
| Se replace sans qu'on le lui demande | M.V. |
| Sang-froid très bon | M.V. |
| Vision et décision bonnes | M.V. |

| Points à améliorer (−) | Signé |
|---|---|
| Fléchit après l'heure de jeu | M.V. |
| Jeu de tête limité | M.V. |
| Récupération limitée | I.F. |

### Panneau 5 : Forme et utilisation (bas gauche)

| Ligne | Valeur |
|---|---|
| Forme | « Irrégulière » (M.V.) |
| Série de l'équipe | V · N · V · D · D |
| Titularisations | 17 titularisations, 2 entrées, 1 absence |
| Minutes jouées | 1 540 |
| Buts / Passes décisives | 2 / 3 |
| Dernier match | Brétigne, 90' |

### Panneau 6 : Statistiques de saison, « Division 2 » (bas centre-gauche)

| Ligne | Valeur |
|---|---|
| Matchs | 19 |
| Buts | 2 |
| Passes décisives | 3 |
| Minutes | 1 540 |

### Panneau 7 : Parcours (bas centre)

| Club | Période |
|---|---|
| US Valbrune | 2026/27, en cours |

**[À VALIDER]** : les clubs précédents ne sont pas dans les données.

### Panneau 8 : Contrat (bas centre-droite)

| Ligne | Valeur |
|---|---|
| Échéance | Juin 2027, dans six mois |
| Clauses | **[À VALIDER]** : non définies, panneau limité à l'échéance |

### Panneau 9 : Contexte (bas droite)

| Ligne | Valeur | Signé |
|---|---|---|
| Connaissance du joueur | Intime | niveau (ch. 11) |
| Leadership | Correct | M.V. |
| Charge | Élevée, 5 matchs en 4 semaines | I.F. |
| Samedi | À ménager, banc suggéré | M.V. |
| Décision attendue | Réponse à la présidente avant jeudi 18 h | E.M. |

### Menu « Actions » **[À VALIDER : actions non définies dans les données]**

Propositions : Déléguer la composition (M. Valiot) · Écrire à la présidente · Ouvrir le point médical.

### Retiré ou remplacé sur l'écran 04

| Dans l'image | Décision | Raison |
|---|---|---|
| « Potentiel important et marge de progression » | remplacé par un constat de fait signé | potentiel interdit |
| 5 carrés de forme du joueur (notes de match) | remplacés par un mot de forme signé et la série de l'équipe | note de match = note cachée |
| Duels aériens %, tacles %, interceptions, passes vers l'avant | retirés | statistiques avancées non prévues |
| Fourchettes numériques par attribut | non affichées ; seuls les mots (bon, limité…) | pas de notes chiffrées par attribut |
| « Zone de prédilection » | retirée | absente des données |
| Salaire dans Contrat | retiré | aucun salaire affiché (voir écran 03) |
| Contexte : « Jeune à fort potentiel », « Investi », « État d'esprit », « Relations : Bonnes », « Statut au club » | retirés | équivalents de moral ou de potentiel, non signés |
| Onglet « Comparaison » | retiré **[À VALIDER]** | risque de classement implicite entre joueurs |
| Rapport d'un recruteur sur un joueur de l'effectif | remplacé par un rapport médical | le recrutement n'observe pas nos joueurs |

---

## À VALIDER PAR RAPHAËL (récapitulatif)

1. Colonnes J/G/N/P/Diff du classement : déduites ou inventées (à ajouter aux données).
2. Salaires : retirés partout. Faut-il les rouvrir en chiffre exact ?
3. Panneaux « Situation du club », « Objectifs du conseil », « Tactique principale », menu « Actions » : proposés, absents des données.
4. Onglets Équipe réserve et U19 (vides), onglet Comparaison (retiré), menu Dynamique (le contenu devra rester en mots, sans jauge).
5. Données de Valcourt : 17 + 2 + 1 = 20 matchs dans `joueurs.js`, alors que 16 journées sont jouées. À corriger ou à expliquer (coupe ?). Son statut (« Remplaçant utile » dans la liste, « Titulaire régulier, ménagé samedi » dans sa fiche) diffère aussi.
6. Âge moyen 25,6 ans et « 4 fins de contrat ≤ 1 an » : calculés sur les 16 joueurs (Aubanel, prêté, exclu du second).

## Comment vérifier

Lire ce fichier à côté des images `ref-01`, `ref-03`, `ref-04` : chaque panneau de l'image a un tableau ici, et chaque retrait est dans la section « Retiré ou remplacé ». Aucune note, étoile, potentiel, valeur marchande ni jauge n'apparaît.
