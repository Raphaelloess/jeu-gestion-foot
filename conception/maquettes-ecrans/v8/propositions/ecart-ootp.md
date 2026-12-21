# Écart de profondeur avec OOTP (2026-12-21)

Note interne : OOTP n'est nommé que dans ce document de travail. On transpose, on ne copie rien. Sources : `recherche/concurrence/ootp-profondeur.md` (veille, partielle : la liste des écrans OOTP n'a pas pu être lue en détail, les écarts reposent sur ses grandes lignes), `arbre-des-menus.md`, `00-synthese.md`. Les numéros « UX 5 », « récit 8 », « éco 3 » renvoient aux 48 idées de la synthèse ; les 12 idées « match-tactique » n'ont pas de numéro dans la synthèse, je les cite par leur titre quand elles y figurent. Je n'ai pas relu les fichiers détaillés des 4 équipes : le croisement est fait sur les titres.

Constat général : notre arbre est large (15 rubriques, environ 150 écrans) et bien lisible. Il est fort sur le pilotage d'une saison, faible sur la vie du monde sur 30 à 100 saisons, sur le réglage des règles, et sur la personnalisation des vues par le joueur. C'est exactement là qu'OOTP fait sa réputation.

## 1. Profondeur actuelle par rubrique

| Rubrique | Profondeur | Pourquoi |
|---|---|---|
| 0 Barre haute et système | Moyenne | Recherche, aide, sauvegardes, Continuer à une seule borne (0.8). Pas de simulation à borne choisie, pas d'alertes perso, pas de notes (veille 14, UX 1, 3). |
| 1 Vue d'ensemble | Moyenne | Profil, contrat, promesses, relations, historique : riche pour le manager. Pas de bilan de saison ni de journal des décisions (UX 7, 4). |
| 2 Boîte de réception | Forte | Catégories, dossiers, décisions, presse. Fil conducteur solide. Manque seulement les filtres/règles de tri du joueur. |
| 3 Effectif | Forte | Quatre vues, prêts, contrats, planification sur trois saisons. Colonnes et tri non personnalisables (veille 5). |
| 4 Dynamique | Forte | Leaders, entretiens, discipline, incidents : plus riche qu'un manuel de gestion classique. |
| 5 Tactique | Très forte | 12 onglets, trois niveaux de complexité, plans conditionnels. Point fort assumé. |
| 6 Entraînement | Moyenne | Plan, groupes, individuel, charge. Pas de point d'étape en cours de programme (veille 8), pas de rapports de progression en mots. |
| 7 Staff | Moyenne | Délégation par domaines et couches tactiques, fiches, recrutement. Délégation en tout ou rien, sans cadre chiffré ni compte rendu (voir système 5). |
| 8 Centre médical | Forte | Diagnostic en fourchette, retour anticipé, historique. |
| 9 Jeunes | Moyenne | Cycle annuel complet mais un seul groupe ; pas d'événements de détection (veille 9). |
| 10 Recrutement | Forte | Réseau, missions, rapports signés, désaccords. Notes privées et étiquettes absentes (veille 10). |
| 11 Transferts | Forte | Dossiers, négo, agents, prêts, rumeurs. IA de marché non décrite côté joueur (réalisme réglable, veille 2). |
| 12 Calendrier | Moyenne | Mois, matchs, présence, échéances. Sans pré-saison structurée (éco 2). |
| 13 Compétitions | Moyenne | Lecture complète, mais règlement en lecture seule ; éditer ou faire évoluer une compétition est hors partie (19.9.2). |
| 14 Statistiques | Forte | Atelier libre, alertes, diagnostic guidé, journal d'essais. Pas d'export, vues non enregistrables (veille 11, UX 5). |
| 15 Club | Moyenne à forte | Finances à six sous-vues, infrastructures, médias. Budgets par département, sponsors, projets absents (éco 3, 4). Histoire : palmarès, records, légendes, sans règles ni panthéon. |
| 16 Jour de match | Forte | Terrain 2D, consignes, mi-temps, tirs au but, revoir. |
| 17 Fiches | Forte | Neuf types de fiches. Pas de notes ni d'étiquettes dessus. |
| 19 Hors partie | Faible à moyenne | Assistant de création en six étapes mais réglages de départ non détaillés (19.2.5), pas de passé du monde, éditeur limité à clubs, joueurs, compétitions, textes. |

## 2. Ajouts classés par intérêt (20)

Ordre : effet sur la réputation de profondeur, puis rapport coût/risque. Aucune idée n'est décidée : tout reste « À VALIDER PAR RAPHAËL ».

**1. Passé du monde généré (nouveau, veille 1).** À la création, on simule 0, 10, 50 ou 100 saisons avant le départ : palmarès, légendes, rivalités, retraités existent dès le premier jour. Argument : un monde fictif sans passé est vide, et c'est la base de l'historique long. Place : 19.2.1 Monde, alimente 15.7, 13.9. Coût : gros. Risque : temps de génération, cohérence des carrières simulées sans moteur de match complet (résultats à produire par le moteur, pas par tirage). Doc : exclusions sur l'historique non lues ; décision de périmètre version 1 requise.

**2. Modules de règles réglables (nouveau, veille 2).** Un interrupteur visible par module (finances, blessures, plafond salarial, règles de transfert) et un « réalisme du marché » indulgent, normal, dur. Argument : la difficulté par réglage, pas par triche ; évite l'interrupteur caché critiqué chez OOTP. Place : 19.2.5 et 0.6 (réglable ensuite seulement entre deux saisons). Coût : moyen. Risque : chaque module coupé doit avoir un comportement défini dans les specs ; réglage sans effet interdit. Doc : ch. 2 exclut les chocs économiques ; à vérifier pour le « dur ».

**3. Vues de tableaux enregistrables partout (UX 5 + veille 5).** Colonnes, tri, filtres, enregistrés sous un nom, partageables via 19.10. Argument : réponse à la plainte la plus nette contre OOTP, et un passionné refait ses listes en trois clics. Place : tous les tableaux (3.2, 10.2, 10.3, 13.5, 14.4), gestionnaire dans 0.6. Coût : moyen. Risque : colonnes interdites (note globale, valeur) à verrouiller dans le catalogue de colonnes. Doc : aucune exclusion connue.

**4. Éditeur de monde complet et bureau du commissaire (veille 3, étend 19.9).** Entre deux saisons, modifier le règlement d'une compétition, ajouter ou retirer un club, étendre ou fusionner une division ; hors partie, éditer tout. Argument : fait vivre le monde sur 50 saisons et permet les variantes. Place : 13.7 (bouton « Proposer un changement »), 19.9.2. Coût : gros. Risque : les clubs de l'ordinateur doivent suivre les mêmes règles (symétrie) ; version en carrière à encadrer pour ne pas tricher. Doc : 19.9.2 existe seulement hors partie.

**5. Délégation fine avec cadre et compte rendu (nouveau).** Au lieu de « confié / je décide », le joueur fixe un cadre (budget maximal, profils exclus, fréquence de validation) et l'adjoint rend un compte rendu signé. Argument : c'est la réponse à la courbe d'apprentissage et à la longue partie ; OOTP fait déléguer par responsabilité. Place : 7.2, bandeaux de délégation, 2.9. Coût : moyen. Risque : élargit la délégation que le doc limite (entraînement, amicaux, contrats de jeunes, presse), à valider ; chaque réglage doit correspondre à un mécanisme réel. Question 18 de l'arbre : non pour les achats.

**6. Mémoire personnelle : notes, étiquettes, journal (UX 1, UX 4, récit 8, veille 10).** Notes libres sur tout joueur, club, agent ; étiquettes cherchables ; journal des décisions en mots signés. Argument : mémoire du manager, aucune valeur chiffrée, s'appuie sur la recherche 0.2. Place : onglet « Notes » des fiches 17.x, bloc-notes en barre haute, journal en 1.6. Coût : petit. Risque : fusionner les trois propositions pour éviter trois écrans proches. Doc : aucune exclusion.

**7. Continuer paramétrable et « simuler jusqu'à » (UX 2, veille 14).** Choisir la borne (prochain match, fin de fenêtre, date, fin de saison) et les arrêts. Argument : rythme maîtrisé sur 30 saisons. Place : 0.8. Coût : petit. Risque : l'accélération ne change jamais un tirage (le moteur produit le résultat identique) ; seul l'affichage change. Doc : arrêts automatiques déjà proposés côté match.

**8. Rapports de mi-parcours d'entraînement (veille 8).** À mi-saison, le staff dit en mots ce que chaque programme a produit, avec option d'arrêt ou de changement. Argument : rend visible l'effet de nos choix sans note, c'est le pendant de leur laboratoire de développement. Place : 6.3, 6.6. Coût : moyen. Risque : ne pas révéler de progression exacte (fourchette signée). Doc : ch. 9 non relu ici.

**9. Almanach du monde (nouveau ; croise UX 12 Atlas).** Archives par saison de chaque compétition, statistiques de carrière de chaque joueur passé, records et séries du monde, comparaison d'époques. Argument : l'historique long n'a de valeur que consultable ; c'est ce qui retient les passionnés de chiffres. Place : 13.9, 15.7, fiches 17.1 (onglet Parcours). Coût : gros (volume de données). Risque : poids des sauvegardes, à borner. Doc : rien contre ; ch. 20 à relire.

**10. Après-carrière et retour des anciens (veille 6, récit 7).** Les retraités deviennent entraîneurs, recruteurs, agents, présidents ou journalistes ; leur histoire reste lisible. Argument : boucle le monde, le staff à embaucher a un passé. Place : 7.4, 17.4, 17.5, 17.6, 17.8. Coût : moyen. Risque : cohérence des fiches et des compétences des personnages. Doc : le doc ne prévoit pas ces carrières ; décision de périmètre.

**11. Panthéon, figures du club et cérémonie (veille 7, récit 9, récit 10).** Règles d'entrée fixées par la compétition, cérémonie annuelle, fiche de chaque intronisé. Argument : but long pour les joueurs formés ; donne du sens aux saisons. Place : 15.7, 13.6. Coût : moyen. Risque : aucun jugement chiffré, texte signé par un journaliste ; recoupe la chronique (récit 1). Doc : ch. 18 exclut les textes de rétrospective générés (à lever).

**12. Finances à granularité de départements (nouveau, + éco 3, 4).** Budgets fixés par le joueur par poste (staff, recrutement, jeunes, médical, voyages), sponsors, projets structurants. Argument : OOTP détaille 7 sources et 8 postes ; nous avons six sous-vues sans enveloppes par département. Place : 15.3.2, 15.3.3, 15.4.3, 3.6. Coût : moyen à gros. Risque : doit rester cohérent avec les règles économiques des specs ; le président peut fixer le budget (option). Doc : ch. 16 exclut les modèles de propriété, ch. 2 les chocs économiques.

**13. Bilan de saison (UX 7).** Écran de fin de saison : objectifs tenus, promesses, finances, jeunes, signé par le président et l'analyste. Argument : ferme la boucle annuelle ; déjà demandé par la relecture UX. Place : 1.3.2 ou 1.1. Coût : petit. Risque : aucun, à fusionner avec cérémonie (récit 10).

**14. Alertes et rappels personnalisés (UX 3).** Le joueur crée « me prévenir si un joueur ciblé passe sous 6 mois de contrat ». Argument : à 30 saisons, la mémoire ne suffit plus ; prolonge 14.10. Place : 14.10, 12.4, 2.5. Coût : petit. Risque : limiter aux faits observables, pas aux notes cachées.

**15. Pyramide vivante (veille 4).** Nouveaux clubs fictifs qui naissent, fusionnent ou font faillite dans les divisions basses. Argument : le monde ne se fige pas ; combiné au passé du monde. Place : 13.x, 15.7, 19.9.2. Coût : gros. Risque : stabilité des calendriers de compétition. Doc : à vérifier (ch. 20, 21).

**16. Journées de détection et tournois de jeunes (veille 9).** Événements annuels où l'on envoie des recruteurs, avec avis signés. Argument : un moment fort du recrutement des jeunes, équivalent football du repêchage sans le copier. Place : 9.3, 10.5, 12.4. Coût : moyen. Risque : calendrier à insérer sans écraser l'agenda de présence (12.3).

**17. Export des données (veille 11).** Tableaux et statistiques exportables dans un format ouvert. Argument : les passionnés le feront de toute façon ; coût faible. Place : 14.9, menu des tableaux. Coût : petit. Risque : l'export ne doit jamais contenir de données cachées (niveau « chiffres » exact).

**18. Départ choisi et scénarios (veille 12, UX 10).** Démarrer à une date du monde généré (été de la saison 3) ou sur un scénario à objectif unique ; défis créés par le joueur. Argument : réduit la courbe d'apprentissage et prolonge la rejouabilité. Place : 19.2.3, 19.4. Coût : moyen. Risque : défis à spécifier (question 23 de l'arbre).

**19. Sécurité de poste réglable (veille 13).** « Ne peut pas être renvoyé » en option au départ, signalée dans le profil. Argument : évite la perte précoce critiquée chez OOTP. Place : 19.2.5, 19.12. Coût : petit. Risque : le doc impose le licenciement : à lever (ch. 5, 16).

**20. Réglages de simulation du monde (nouveau).** Fréquence des blessures, vitesse de vieillissement du marché, taille des effectifs de l'ordinateur, réglables comme curseurs de monde, jamais comme curseurs de match. Argument : équivalent de leurs curseurs de simulation, sans toucher au moteur de match. Place : 19.2.5, 0.6. Coût : moyen. Risque : élevé pour le principe « reproduire le vrai football » : chaque curseur doit rester dans une plage réaliste appuyée par une source. À VALIDER.

Idées déjà proposées non reprises ici car moins liées à la profondeur d'organisation : Son et commentaire, Accessibilité étendue, Traditions du club, Courrier des supporters, Échos de la semaine, Chronique, Fuites. Elles restent à décider séparément.

## 3. Cinq systèmes de profondeur

**A. Monde et règles réglables** (ajouts 2, 12 en partie, 19, 20). Un seul catalogue de règles du monde, fixé à la création, modifiable seulement entre deux saisons, avec un interrupteur visible par module. Écrans qui en dépendent : 19.2.1, 19.2.5, 0.6, 13.7, 15.3.5, 19.12, 11.8.

**B. Mémoire longue du monde** (ajouts 1, 9, 10, 11, 15). Une base d'histoire consultable : saisons, carrières, records, retraités, panthéon. Écrans : 15.7, 13.9, 13.6, 1.6, 17.1 à 17.8, 7.4, 19.2.1.

**C. Outils d'édition du monde** (ajouts 4, 15, 18). Un même éditeur sert hors partie et, encadré, entre deux saisons : clubs, joueurs, compétitions, règlement, scénarios. Écrans : 19.9, 19.10, 19.4, 13.7, 19.2.3.

**D. Personnalisation des vues et du rythme** (ajouts 3, 6, 7, 14, 17). Colonnes, filtres, notes, étiquettes, alertes, borne de simulation, export. Écrans : 3.2, 10.2, 10.3, 13.5, 14.4, 14.9, 14.10, 17.x, 0.8, 0.6.

**E. Délégation fine** (ajouts 5, 8, 12). Le joueur fixe un cadre, l'adjoint exécute et rend compte, en mots signés. Écrans : 7.2, 2.9, 5.9.3, 6.3, 6.6, 10.5, 11.x, 15.3. C'est aussi la parade à la critique d'OOTP sur la complexité.

## 4. Ce que Raphaël peut vérifier

Lire le tableau 1 et le comparer à `arbre-des-menus.md` : chaque rubrique citée existe dans l'arbre. Vérifier que les ajouts 1 à 20 ne contiennent aucune note, étoile, valeur marchande ni jauge de moral : c'est le cas, les points sensibles sont signalés en « Risque ».

## 5. À VALIDER PAR RAPHAËL

- Périmètre de version 1 pour le passé du monde, la pyramide vivante, l'après-carrière (ajouts 1, 10, 15).
- Élargir la délégation au-delà de ce que le doc prévoit (ajout 5).
- Lever l'exclusion des textes de rétrospective (ch. 18) pour le panthéon (ajout 11) et le licenciement imposé (ajout 19).
- Curseurs de simulation du monde (ajout 20) : acceptables ou non au regard du principe « reproduire le vrai football ».
- Limite de cette analyse : la veille OOTP est partielle (liste des écrans non lue). Une seconde veille sur leurs écrans par menu confirmerait ou corrigerait le tableau 1.
