# Contenu des écrans ACCUEIL et RECRUTEMENT (pour maquette visuelle)

Club : FC Marenval. Manager : Étienne Carvalle. Staff : adjoint Marc Valiot, médecin Dr Inès Ferrand, recruteur Paul Dessange. Toutes les données sont fictives.
Sources : chapitres 25 et 11. Niveau d'information montré : « fourchettes » (les variantes mots et chiffres sont en bas de chaque écran).

---

# Écran 1 : ACCUEIL (boîte de messages)

À QUOI IL SERT : « Que se passe-t-il dans mon club et que dois-je faire maintenant ? »
COMMENT ON Y ARRIVE : écran d'ouverture du jeu ; 1 clic depuis n'importe quel écran (onglet « Messages »).
SPÉCIFICATIONS LIÉES : aucune spec d'écran n'existe encore pour les messages ; données issues du recrutement (ch. 11), de l'effectif, des finances.

## Disposition
```
+--------------------------------------------------------------------+
| Barre haute : FC Marenval | Sem. 12, 14 déc. | Onglets d'écrans     |
+------------------------+-------------------------------------------+
| BOÎTE DE MESSAGES      | LECTURE DU MESSAGE SÉLECTIONNÉ            |
| (liste, du plus récent)| Titre, signature, date                    |
| [!] à traiter          | Texte                                     |
| [ ] informatif         | Boutons de réponse                        |
+------------------------+-------------------------------------------+
| [ AVANCER JUSQU'AU PROCHAIN ÉVÉNEMENT ]  Prochain : match, sam. 20 |
+--------------------------------------------------------------------+
```

## Contenu de chaque zone
Liste (chaque ligne : expéditeur, objet, date, pastille « à traiter » si une décision est attendue) :
1. [!] Marc Valiot (adjoint) : « Le plan pour samedi, à confirmer » : 14 déc.
2. [!] Paul Dessange (recruteur) : « Rapport sur Tomas Aubrenne, ailier » : 14 déc.
3. Dr Inès Ferrand (médecin) : « Retour de Lucas Verdane : reprise possible, prudence » : 13 déc.
4. Marc Valiot : « Séance de la semaine : mise en place défensive » (travail délégué, compte rendu) : 12 déc.
5. Direction du club : « Budget de la saison, point d'étape » : 10 déc.

Volet de lecture (exemple, message 3) :
- « Lucas Verdane peut reprendre à l'entraînement collectif. Je le juge à risque de rechute faible à moyen sur trois semaines. Je limiterais ses minutes à 45 samedi. » Signé Dr Inès Ferrand, médecin.
Bandeau bas : bouton d'avance + nom et date du prochain événement. Le bouton est grisé si un message « à traiter » bloque (voir États).

Règle : chaque message porte une signature d'une personne nommée ; aucun message anonyme ni « système ». Les messages de la direction sont signés par une personne (la présidente du club, nom fictif Élodie Marchetaux).

## Actions
- Clic sur une ligne : ouvre le message à droite (1 clic).
- Boutons de réponse selon le message : « Confirmer », « Modifier » (mène à l'écran concerné : tactique, effectif…), « Plus tard ».
- « Ouvrir le rapport » (message 2) : mène à l'écran Recrutement, fiche du joueur.
- **Avancer jusqu'au prochain événement** : fait avancer le temps jusqu'au prochain message à traiter, match ou fin de période ; s'arrête avant tout événement qui demande une décision. 1 clic, action la plus fréquente.
- Délégation : sous chaque message de travail délégué, lien « Changer ce que je confie à Marc Valiot » (entraînement, amicaux, contrats des jeunes, presse).

## États
- Vide : « Aucun message. Tout est à jour. » ; le bouton d'avance est actif.
- Chargé : liste ci-dessus ; non lus en gras.
- Information manquante : message sans détail « Paul Dessange n'a pas encore de rapport sur ce joueur ».
- Périmé : un message à traiter dont l'échéance est passée devient « Expiré » avec la conséquence en une phrase signée (ex. cible partie signer ailleurs).
- Variantes d'information : mots (« risque faible »), fourchettes (« 2 à 4 semaines »), chiffres exacts (« 3 semaines ») ; la signature reste.

## Ce qu'on ne montre pas
Pas de note globale, pas de valeur marchande, pas de jauge de moral (l'ambiance du vestiaire se dit en mots par l'adjoint, jamais en barre), aucune vérité cachée (état réel des attributs, fragilité exacte).

---

# Écran 2 : RECRUTEMENT

À QUOI IL SERT : « Qui puis-je recruter, que sait-on vraiment de lui, et combien de temps ai-je pour décider ? » (l'information contre le temps)
COMMENT ON Y ARRIVE : onglet « Recrutement » (1 clic), ou « Ouvrir le rapport » depuis un message (1 clic).
SPÉCIFICATIONS LIÉES : ch. 11 (aucune spec dans specs/ n'est citée dans la consigne).

## Disposition
```
+--------------------------------------------------------------------+
| Recrutement | Cibles | Missions | Bilan des recruteurs | Fiches poste|
+--------------------------+-----------------------------------------+
| LISTE DES CIBLES         | FICHE DU JOUEUR SÉLECTIONNÉ             |
| classée par adéquation   | En-tête : nom, âge, poste, club         |
| au système, incertitude  | CONNAISSANCE : niveau + qui a vu + quand|
| comprise                 | RAPPORT signé (forces, doutes, avis)    |
|                          | ATTRIBUTS (mots/fourchettes, signés)    |
|                          | Concurrence / délai                     |
+--------------------------+-----------------------------------------+
| Actions : [Demander une mission] [Aller le voir] [Entretien] ...   |
+--------------------------------------------------------------------+
```

## Contenu de chaque zone
**Liste des cibles** (colonne : nom, poste, âge, niveau de connaissance en mot, adéquation en mot, délai) :
| Joueur | Poste | Âge | Connaissance | Adéquation au système (Marc Valiot) | Délai |
|---|---|---|---|---|---|
| Tomas Aubrenne | ailier droit | 21 | suivi | bonne, avec doute | libre dans 3 semaines |
| Hugo Ferlande | milieu relayeur | 27 | aperçu | à confirmer | contrat : 6 mois |
| Yanis Torvelle | défenseur central | 19 | signalé | inconnue | aucun |
Les six niveaux, du plus au moins connu : intime, connu, suivi, aperçu, signalé, inconnu. Un joueur « inconnu » n'apparaît pas dans la liste.

**Fiche, bloc Connaissance** (exemple Tomas Aubrenne) :
- Niveau : **suivi** (4 sur 6 niveaux, affiché en mot et en cran de trait, pas en note).
- « Vu par Paul Dessange : 4 matchs, dernier il y a 9 jours. » « Aperçu par Marc Valiot : 1 match, il y a 5 semaines. »
- Vieillissement : « La connaissance vieillit : sans nouvelle observation d'ici 6 semaines, passage à « aperçu ». Plus rapide pour un jeune. » (délai exact à valider, voir fin)
- Ce qui n'a pas été vu : « Jeu de tête : jamais observé. Régularité : série trop courte. »

**Bloc Rapport** (signé Paul Dessange, recruteur, le 14 déc.) :
- Appréciation : « Ailier vif, utile en transition, dribbleur courageux. »
- Trois forces : vitesse de démarrage, dribble en un contre un, jeu sans ballon. Trois doutes : placement défensif, jeu de tête non vu, a joué contre des adversaires modestes.
- Comparaison : « Plus rapide que Mathis Corvelin (effectif), moins complet. »
- Recommandation : « À suivre de près. » Confiance : moyenne. Biais connu de Paul : penche vers la technique (rappel discret).
- Désaccord possible : si un second avis existe, affiché à côté, signé : « Marc Valiot : plus réservé, je l'ai vu sur un seul match. »

**Bloc Attributs** (niveau fourchettes, chaque ligne signée) :
- Vitesse : « rapide à très rapide » : Paul Dessange.
- Technique : « bonne à très bonne » : Paul Dessange.
- Mental : « à peine connu » : Paul Dessange (huit matchs ou plus nécessaires).
- Potentiel : « peut devenir très bon, avec réserve » : Paul Dessange.
- Fragilité : « inconnue avant visite médicale » : Dr Inès Ferrand (la visite révèle, selon le centre médical).
Variantes : mots seuls (« rapide ») avec degré de confiance (« confiance moyenne ») ; chiffres exacts (« 14 à 16 » devient « 15 ») avec l'incertitude visible en parallèle.

**Bloc Concurrence et délai** : « Deux clubs le suivent, selon Paul Dessange. Un suivi trop appuyé peut faire monter son prix. » Pas de prix affiché ici ; le montant n'apparaît qu'en négociation, hors de cet écran.

**Bilan des recruteurs** (onglet) : tableau : recruteur, recommandations passées, ce que les joueurs sont devenus, en mots (« Paul Dessange : juste sur la technique, optimiste sur le mental »).

## Actions
- Clic sur une cible : fiche à droite.
- Demander une mission à Paul Dessange (balayer une zone, suivre un joueur, un club ou une compétition) : crée une mission, un message de retour signé arrive sur l'Accueil.
- Aller le voir (manager) : observation sans biais de recruteur, coûte une absence du club (agenda).
- Entretien avec le joueur / Demander des références / Essai d'une semaine (joueurs libres) / Visite médicale (Dr Inès Ferrand) : chacun renseigne un autre aspect ; tous mènent à un message de retour signé.
- Ajouter à la liste / Retirer / Passer à l'offre (mène à l'écran de négociation, hors de cette maquette).
- Filtres : poste, âge, statut (libre, fin de contrat, prêt).

## États
- Vide : « Aucune cible. Demandez une mission à Paul Dessange » + bouton.
- Chargé : exemple ci-dessus.
- Information manquante : attribut « jamais observé » en grisé avec « à observer : jeu de tête ».
- Information périmée : bandeau orange « Dernière observation il y a 11 semaines : estimations moins sûres » ; les fourchettes s'élargissent à l'écran.
- Cible partie : ligne barrée « signé ailleurs le 12 déc. ».

## Ce qu'on ne montre pas
Prix, valeur marchande, note globale, jauge de moral ou de motivation en barre ; vraies valeurs des attributs ; risque d'adaptation exact (seulement estimé par les recruteurs) ; fragilité réelle avant la visite ; qui est en réalité le meilleur joueur.

---

## À valider par Raphaël
1. Rythme du vieillissement de la connaissance (délai avant de perdre un niveau) : le doc dit seulement que l'incertitude remonte, surtout pour les jeunes. Proposition : 6 semaines pour un jeune, 10 pour un adulte.
2. Le niveau de connaissance s'affiche-t-il en cran de trait en plus du mot ? Le doc dit « en mots ». Proposition : mot seul, avec trait discret facultatif.
3. Le bouton d'avance s'arrête-t-il sur tout message « à traiter » ou seulement sur certains types ? Le doc ne le précise pas. Proposition : sur ceux qui ont une échéance.
4. Où apparaît le prix d'une cible (négociation) : à définir dans une maquette « Négociation », hors ce document.
5. Qui signe les messages de la direction (présidente fictive Élodie Marchetaux) : le doc ne définit pas ce personnage.
6. Le comparatif « plus rapide que X de l'effectif » reste-t-il en mots : proposition oui.
