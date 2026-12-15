# Audit anti-IA de la maquette v5 : Avocat du diable (2026-12-15)

Résumé fidèle du rapport rendu (l'agent n'a pas d'outil d'écriture ; le texte intégral est dans la séance du fil). Lu : brief, 14 captures, `maquette/donnees/*`. Non lancé : la maquette interactive.

## Bloquants
1. Le mode « Chiffres » affiche des valeurs sur 20 par attribut (fiche, effectif, recrutement, messagerie) : contredit « pas de note sur 20 » ; le doc (ch. 25) prévoit pourtant des chiffres exacts optionnels. À trancher par Raphaël.
2. Le match 2D affiche un but écrit d'avance (41') ; le moteur produit le résultat, jamais l'inverse. Un toast l'avoue ; à étiqueter « simulation fictive ».

## Fragilités
- Lieux illisibles sur 5 écrans sur 7 (tasse = rectangle gris, lampe = polygone, carte punaisée = blob, photos agrafées = carrés noirs) ; on change de fond d'écran, on ne se déplace pas.
- Messagerie = client mail à deux volets habillé en papier ; bascule Mots/Fourchettes/Chiffres inutile dans la liste ; boîte non triée par heure ; 300 px de vide.
- Même dispositif partout : feuille crème, ruban jaune, ombre dure unique, signature Caveat bleue pour tout le monde ; pas de machine à écrire pour les rapports.
- Effectif : cellules tronquées (« Récidive possi… »), Statut redondant avec Condition, colonnes Forme/Condition sans signature, contraste faible de la colonne Nat.
- Entraînement : la planchette couvre 70 % de l'écran, pluie et nuit quasi identiques, aucune vraie capture de nuit ; panneau de démonstration trop gros.
- Fiche d'un joueur du club posée sur le lieu Recrutement ; portraits tous au même gabarit ; onglets vides.
- Recrutement pas « très dense » (8 lignes).
- Causerie = formulaire en 3 étapes ; échoue au test des 3 secondes. Banc : 22 pastilles sans noms, aucun fil d'événements, alerte non pointée, ballon sur un numéro ; mi-temps vide à 55 %.

## Incohérences de données
« Cinq matchs en dix-sept jours » faux (28 jours au calendrier) ; bandeau Effectif (Maury, Valcourt) contre tableau (Valcourt, Lemoine) ; contrat de Velasco « inconnu » alors que la négociation est ouverte ; « mission en cours » contre « part mardi » ; toast d'allègement déjà appliqué ; Continuer actif avec décisions en attente en 01b ; « dix-neuf minutes » pour deux grandeurs ; nationalités aux noms incohérents entre club et marché ; adversaire AS Verchamp (le brief citait Saint-Aubry : changement volontaire de la Conception) ; noms proches de réels à faire contrôler (Plaine-Haute, Cap-Rouge, Brétigne, Hrabal, Armorie).

## 5 corrections les plus rentables
1. Réparer les contradictions de données. 2. Trancher « Chiffres » et ôter la bascule des messages ; marquer le score fictif. 3. Tableaux lisibles (largeurs, statut/condition, tri de la boîte, contraste). 4. Donner une présence aux lieux (Entraînement et Messagerie d'abord ; objets reconnaissables ; vraie nuit). 5. Rendre le match lisible (noms, alerte pointée, fil d'événements, mi-temps).
