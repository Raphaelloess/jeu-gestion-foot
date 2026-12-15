# Maquettes v2 : navigation et écrans du club (Valbrune)

Écran 1440×900. Fond très sombre, tout l'écran teinté grenat de US Valbrune (dégradé grenat sombre à gauche, barre latérale grenat). Panneaux sombres translucides, titres en petites capitales colorées avec chevron (› MESSAGES). Données d'exemple : manager Étienne Carvalle, adjoint Marc Valiot, médecin Dr Inès Ferrand, recruteur Paul Dessange, présidente Élodie Marchetaux. Date d'exemple : mar. 15 déc. 2026, 10:00. Chiffres : niveau « mots » par défaut ; entre crochets, ce que montrent « fourchettes » et « exacts ».

## 1. Navigation

### Barre latérale (gauche, 150 px, icône + libellé)
Accueil · Boîte · Effectif · Planificateur · Dynamique · Tactique · Centre de données · Staff · Entraînement · Centre médical | Calendrier · Compétitions · Recrutement · Transferts | Infos club · Vision du club · Finances · Centre de développement. Rubrique active : liseré clair à gauche. Pastille rouge sur Boîte (messages à traiter).
Pour nous : « Dynamique » = relations et vestiaire en mots signés (jamais de jauge de moral) ; « Planificateur » = effectif par poste et contrats à venir ; « Vision du club » = projet de la présidente et objectifs de saison.

### Barre du haut
`‹ ›` historique de navigation · écusson (clic = Infos club) avec chevrons de changement de rôle · champ de recherche qui affiche le contexte (« US Valbrune · 3e en Division 2 ») · menu ☰ (sauvegarder, options, niveau d'information) · date et heure · gros bouton rouge **CONTINUER »**.
CONTINUER avance jusqu'au prochain événement (ch. 25). Il s'arrête sur tout message « À traiter ». Libellé variable : « CONTINUER », « JOUER LE MATCH », « DÉBUT DE SAISON ».
Sous la barre : onglets de la rubrique, avec menus déroulants (chevron ⌄) pour les sous-pages.

### Menus déroulants par rubrique
- **Boîte** : Boîte · Actualités · Rumeurs de transferts · Autour du monde · Mercato (jour de clôture).
- **Effectif** : Aperçu · Contrat · Développement · Rapports (signés) · Discussion · Comparaison · Historique. Pas de « Transfert » ici : le prix n'apparaît qu'en négociation.
- **Infos club** : Profil · Général · Actualités · Installations · Affiliations ⌄ · Historique ⌄.
- **Calendrier** : Mois · Liste · Matchs · Événements du club.
- **Finances** : Résumé · Revenus · Dépenses · Contrats et salaires · Transferts (trésorerie et comptabilité côte à côte) · Prêts et apports.
- **Staff** : Équipe · Délégation · Rapports · Recrutement du staff.

## 2. Boîte de messages (fil conducteur)

À QUOI IL SERT : « Qu'est-ce qui m'attend, et de qui ? » Accès : Boîte, 1 clic (premier écran à l'ouverture d'une partie).

```
[Boîte] [Actualités ⌄] [Rumeurs] [Autour du monde] [Mercato]
┌ DOSSIERS ┐┌ › MESSAGES (liste) ──────────────────┐┌ › LECTURE ──────────────┐
│ Tout  14 ││ ● Marc Valiot, adjoint   14 déc.     ││ Le plan pour samedi     │
│ À traiter││   Le plan pour samedi, à confirmer   ││ De : Marc Valiot        │
│ Staff    ││ ● Paul Dessange, recruteur  14 déc.  ││ Boutons d'action        │
│ Joueurs  ││   Rapport sur Tomas Aubrenne, ailier ││ [Confirmer] [Modifier]  │
│ Recrut.  ││   Dr Inès Ferrand, médecin  13 déc.  ││ [Changer ce que je      │
│ Direction││   Saint-Aubry : reprise légère…      ││  confie à Marc Valiot]  │
└──────────┘│   Élodie Marchetaux, présidente 10 déc││                         │
            └──────────────────────────────────────┘└─────────────────────────┘
```
- Colonnes de la liste : pastille « à traiter », expéditeur nommé + fonction, objet, date. Aucun message anonyme ni « système ».
- Lecture : corps du message, estimations signées (« Selon Paul Dessange, Aubrenne est… »), boutons d'action propres au message (confirmer, répondre, ouvrir la fiche, ouvrir l'écran concerné).
- Actions : clic = lecture ; double clic = écran lié ; marquer lu ; épingler. États : boîte vide (« Rien à traiter. Marc Valiot s'occupe du reste. ») ; message périmé : grisé avec « Sans objet depuis le 16 déc. ».

### Actualités (façon journal)
Onglet Actualités, tablette centrée, bandeau « La Gazette du Sud » (titre fictif), sous-titre « Le sport vu de la région ». Bandeau d'alerte une ligne (« Aubrenne incertain pour samedi », signé Dr Ferrand).
```
┌ À LA UNE (écusson + visuel) ┐┌ 4 articles + vignette ┐┌ RAPPORTS DE PRÉSAISON ┐
│ Division 2 : le mercato     ││ Valbrune recrute…      ││ ▪ Rapport : Cap-Rouge │
│ d'hiver s'ouvre             ││ Offre de Plaine-Haute  ││ ▪ Rapport : Mont-Clair│
│  • Plaine-Haute offre…      ││ Rapport : Saint-Aubry  ││ ▪ …                    │
│  • Mont-Clair approche…     ││ Prêt demandé pour…     ││                        │
├─────────────────────────────┴┴────────────────────────┴┴────────────────────────┤
│ Gros visuel d'article (bas gauche)        │ Brèves d'autres ligues avec vignette  │
```
Chaque article porte le nom du journaliste (3 ou 4 voix, ton propre) ; les rumeurs de transfert sont marquées « Rumeur, fiabilité du journaliste : variable » (ch. 18). Montants publiés flous (« plus de 2 M€, bonus compris »). Aucun portrait de joueur avec valeur. Clic sur un titre : article plein écran ; clic sur un joueur cité : sa fiche.

## 3. Infos club (Profil)

À QUOI IL SERT : « Où en est mon club, et qui le porte ? » Accès : barre latérale > Infos club, 1 clic. Données : specs infrastructures (ch. 17), calendrier, réputation.

```
‹ › [écusson] Recherche : US Valbrune · 3e en Division 2 ⌄    mar. 15 déc.  [CONTINUER »]
[Profil] [Général] [Actualités] [Installations] [Affiliations ⌄] [Historique ⌄]
┌ ÉCUSSON ┐┌ LOGO ┐┌ › IDENTITÉ ──────────────────────┐┌ MAILLOTS (3) ───────────┐
│ (sans   ││      ││ Nation  Pays fictif de Valdor    ││ Domicile grenat         │
│ étoiles)││      ││ Championnat  Division 2          ││ Extérieur noir          │
└─────────┘└──────┘│ Place  3e   Forme  V V N D V      ││ Troisième gris clair    │
                   │ Réputation  Solide en D2 (Marc V.)││ (maillots fictifs,      │
                   │ Installations :                   ││ sans sponsor réel)      │
                   │ Terrain d'entraînement  Correct   │└─────────────────────────┘
                   │ Centre médical  Bon (Dr Ferrand)  │
                   │ Centre de formation  Correct      │
                   │ Stade  Bon                         │
                   └───────────────────────────────────┘
[Aperçu] [Matchs et résultats] [Historique] [Personnel] [Mouvements]
┌ › PROCHAINS MATCHS (rangée d'écussons) ──────────────────────────────────────┐
│ Saint-Aubry (D) Sam. 19 déc.  League │ Cap-Rouge (E) 23 déc. │ Mont-Clair… │
├ › CLASSEMENT ─────────────┐┌ › STADE (photo) ──────┐┌ › CAPITAINE… ────────┐
│ Pos Équipe J G N P Bp Bc Diff Pts ││ Stade Pierre-Vallet   ││ CAPITAINE            │
│ 1 Plaine-Haute 17 11 3 3 31 14 +17 36││ Capacité 12 400       ││ Hugo Dernac, 31 ans  │
│ 2 Mont-Clair   17 10 4 3 …    34 ││ Surface Herbe          ││ DC · pied droit      │
│ 3 US Valbrune  17  9 5 3 28 15 +13 32││ Pelouse  Bonne (lisse)││ Rôle : leader (mots) │
│ 4 Cap-Rouge …                     ││ Chantier : aucun       ││ VICE-CAPITAINE …     │
├ › MATCHS ET RÉSULTATS ────┐        ││ [Travaux ▸]            ││ JOUEUR CLÉ …         │
│ 12/12 D Cap-Rouge  V 2-0 (1L) │    │└────────────────────────┘│ JEUNE À SUIVRE …     │
│ 19/12 D Saint-Aubry  (1L)     │    │ Bilan saison : J 17 G 9 N 5 P 3 · Bp 28 Bc 15 · Diff +13 │
└───────────────────────────┘                                      └──────────────────────┘
```
- Réputation et installations **en mots** (échelle fixe : Modeste, Correct, Solide, Très bon, Exceptionnel ; 5 niveaux ch. 17), signées : réputation par Marc Valiot, médical par Dr Ferrand, formation et terrain par Marc Valiot. Niveau « fourchettes » : niveau 2 à 3 sur 5 ; « exacts » : niveau 3/5. **Jamais d'étoiles.**
- Stade : capacité (nombre exact, fait public), surface, état de la pelouse en mots (Parfaite, Bonne, Usée, Mauvaise). Pendant travaux : « Capacité réduite : 10 800 jusqu'au 28 fév. ».
- Classement : points, victoires, nuls, défaites, buts, différence ; Valbrune surlignée, zones (montée, barrages, relégation) en bandes colorées avec libellé (pas seulement la couleur). Menu Étapes/Tableau.
- Quatre cartes (portrait, nom, âge, poste, pied, durée au club) : capitaine, vice-capitaine, joueur clé, jeune à suivre. Dessous : **salaire hebdomadaire** (données du contrat, pas une valeur) ; pas de fourchette de prix, pas d'étoiles. Le jeune porte la mention « Potentiel : à confirmer, selon Paul Dessange » en mots et connaissance (niveau 1 à 6, ch. 11) sous forme de libellé : « Peu observé ».
- Rangée des prochains matchs : écusson, adversaire, lieu (D/E/N), dans N jours, compétition. Clic : fiche du match.
- Actions : clic carte = fiche joueur ; clic équipe du classement = Infos club de cet adversaire (mêmes règles, information imparfaite) ; clic match = Calendrier.
- États : début de saison, classement à zéro et « Aucun match joué » ; adversaire peu connu : « Peu de renseignements (Paul Dessange) ». Pas de capitaine désigné : carte vide + bouton « Désigner » (À VALIDER, voir fin).

## 4. Calendrier

À QUOI IL SERT : « Quand joue-t-on, que faut-il préparer ? » Accès : Calendrier, 1 clic. Détail dans specs calendrier.

```
[Mois] [Liste] [Matchs] [Événements ⌄]            ‹ Décembre 2026 ›   [Aujourd'hui]
┌ › DÉCEMBRE ─────────────────────────────────────┐┌ › À VENIR ─────────────────┐
│ L  M  M  J  V  S  D                              ││ Sam. 19 déc. 15:00         │
│          ... 15 ●  16  17  18  19 ◆D 20          ││ Saint-Aubry (D), Division 2│
│ ◆ match  ▲ entraînement  ● aujourd'hui  ✚ visite ││ Adversaire : forme V V D N V │
│ ✦ clôture de l'exercice  ⇄ mercato               ││ [Préparer le match] [Tactique]│
│ Jour : séance « mise en place défensive » (M.Valiot)││ Entraînement du jour :    │
└──────────────────────────────────────────────────┘│ Repos des titulaires       │
```
Colonnes (vue Liste) : Date · Événement · Lieu · Compétition · Statut (confirmé, à confirmer, délégué à Marc Valiot). Actions : clic jour = détail ; « Préparer le match » ouvre Tactique ; « Changer ce que je confie » ouvre Staff > Délégation. Menu Événements : matchs amicaux, trêves, ouverture/clôture du mercato, clôture de l'exercice (date fixe chaque été, ch. 15). Vide : « Aucun événement cette semaine. CONTINUER avance au prochain. »

## 5. Finances

À QUOI IL SERT : « Mon club tient-il, et qu'en dit la présidente ? » Accès : Finances, 1 clic. Données : ch. 15, uniquement ce qu'il définit. **Aucune valeur de joueur.**

```
[Résumé] [Revenus] [Dépenses] [Contrats et salaires] [Transferts] [Prêts et apports]
┌ › ÉTAT DU CLUB ──────────────────────────────────────────────────────────────┐
│ « Les comptes sont sains, mais le budget transferts est serré. »             │
│ Élodie Marchetaux, présidente · Règle financière : Dans les clous (coût       │
│ d'effectif sous le plafond)  [Fourchette : 68 à 74 % des recettes]            │
├ › TRÉSORERIE ──────────────┐┌ › BUDGET ───────────────┐┌ › MASSE SALARIALE ──┐
│ Solde  Confortable [1,9 M€]││ Transferts  Limité      ││ Salaires  Élevée    │
│ Mois : recettes > dépenses ││ [≈ 600 k€] (Marchetaux) ││ [≈ 3,4 M€ / saison] │
│ Courbe 12 mois (sans axe   ││ Salaires  Plein         ││ Part des recettes   │
│ en mots, valeurs au survol)││ [Reste ≈ 150 k€]        ││ Haute [71 %]        │
├ › RECETTES (par poste) ────┴┴─────────────┐┌ › DÉPENSES (par poste) ──────────┐
│ Poste           Ce mois  Saison  Tendance ││ Poste          Ce mois Saison Tend. │
│ Billetterie     Bon      [1,1 M€]  ↗      ││ Salaires joueurs Fort  [2,9 M€]  →  │
│ Droits télé     Stable   [1,4 M€]  →      ││ Staff            Moyen [0,4 M€]  →  │
│ Sponsor principal Stable [1,0 M€]  →      ││ Entretien        Faible [0,2 M€] ↗  │
│ Boutique        Faible   [0,15 M€] ↗      ││ Centre formation Moyen [0,3 M€]  →  │
│ Ventes, primes  Aucune   [0]       –      ││ Remboursements   Faible [0,2 M€] →  │
├ › SPONSOR ──────────────────────────────────┬ › FINANCEMENT ───────────────────┤
│ Sponsor fictif « Brasserie Sud-Vallée »      │ Emprunt : aucun · Apport de la    │
│ Contrat jusqu'en juin 2028 · [Renégocier]    │ présidente : possible [Demander]  │
└──────────────────────────────────────────────┴──────────────────────────────────┘
```
- Chaque montant : mot par défaut ; fourchette (niveau 2) entre crochets ; chiffre exact (niveau 3). Signature : budget et état du club par la présidente Élodie Marchetaux ; masse salariale, contrats par Marc Valiot ; billetterie par la présidente.
- Onglet Transferts : pour chaque opération, **deux colonnes côte à côte, « Effet trésorerie » et « Effet comptable »** (amortissement, plus-value ou perte), selon ch. 15. Sans valeur de joueur : on montre prix payé et salaire réels du contrat signé, jamais une estimation de valeur.
- Onglet Contrats et salaires : joueur, poste, salaire hebdomadaire (donnée de contrat), fin de contrat, coût d'effectif annuel (salaire + amortissement + commission).
- Actions : [Fixer le budget transferts] (demande à la présidente, réponse par message) ; [Prix des billets] ; [Renégocier le sponsor] ; [Demander un apport] ; [Emprunter] ; clic poste = détail mensuel.
- États : crise (salaires impayés) : bandeau rouge « Salaires impayés » + message de la présidente ; interdiction de recruter : bandeau « Recrutement interdit jusqu'à la clôture ». Donnée périmée : « Clôture du 31 mai, mise à jour dans 12 jours ».
- Ne jamais montrer : notes, valeur marchande, jauge de moral, valeurs d'attributs.

## À VALIDER PAR RAPHAËL
1. Échelle de mots des installations et de la réputation (Modeste → Exceptionnel) : le doc donne 5 niveaux pour les installations, pas les mots.
2. Capitaine et vice-capitaine : le doc n'en définit pas le choix ; proposé : désignation par le manager depuis l'effectif.
3. Salaire hebdomadaire sous les cartes : donnée de contrat, jugée admissible, à confirmer.
4. « Actualités » en journal : règle de signature des journalistes (ch. 18) ; nom « La Gazette du Sud » fictif à confirmer.
5. Budget transferts : la présidente fixe-t-elle seule le plafond, ou le joueur le propose-t-il ? Le doc ne le tranche pas.
6. Réputation de club : cinq mots affichés, signés Marc Valiot ; sa construction n'est pas spécifiée.
