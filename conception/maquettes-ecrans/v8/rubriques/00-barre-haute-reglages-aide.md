# Rubrique 0 : barre haute, aide, réglages, Continuer

Présente sur tous les écrans de partie (sauf 16.2 où le Continuer devient la vitesse).

## 0.1 à 0.4 et 0.7 : éléments de la barre

| Id | Contenu | Actions | Liens | Quand |
|---|---|---|---|---|
| 0.1 Précédent/Suivant | Historique des écrans visités | Flèches, Alt+← / Alt+→ | écran précédent | toujours |
| 0.2 Recherche | Champ « Rechercher un joueur, un club, une compétition… ». Résultats groupés : Joueurs (nom, poste, club ; niveau de connaissance), Clubs, Compétitions, Staff, Agents, Messages. Aucun prix, aucune note | Taper, ↑↓, Entrée ; filtre par type ; récents | 17.1/17.2 (joueur), 17.3 (club), 13 (compétition), 17.4/17.5, 2.9 | toujours ; un joueur inconnu du staff apparaît « inconnu » avec club et âge seulement |
| 0.3 Boîte | Icône, badge = nombre non lus ; point d'alerte si décision en attente | Clic | 2 | toujours |
| 0.4 Staff | Icône | Clic | 7.1 | toujours |
| 0.7 Date, heure, météo | « Mar. 15 déc. 2026 », « Matin (09:00) / Après-midi », météo en mot et température (Dégagé, Couvert, Pluie, Gel). Infobulle : prochain match (date, adversaire, lieu, heure) | Clic | 12.1 | toujours |

## 0.5 Aide

**But** : comprendre un écran ou un terme sans quitter la partie.

| Id | Panneaux et données | Actions | Liens | Quand |
|---|---|---|---|---|
| 0.5.1 Aide de l'écran | Texte court : à quoi sert l'écran, ce que signifient mots et fourchettes, qui signe quoi | Fermer, « Voir le glossaire » | 0.5.2 | toujours (touche F1) |
| 0.5.2 Glossaire | Entrées : six niveaux de connaissance ; trois niveaux d'information ; termes de tactique (photo, rôle, lien, circuit…) ; termes de marché (valeur comptable, produit net, clause) | Recherche, retour à l'écran | écrans concernés | toujours |
| 0.5.3 Conseils de l'adjoint | Les premières semaines : commentaires de M. Valiot, un par situation (première composition, première séance, premier message à décision). Infobulles pour le reste | Marquer lu, « Ne plus afficher » | écran concerné | premières semaines ; format exact **à spécifier** |
| 0.5.4 Raccourcis | Tableau touche/effet (Espace = Continuer, Échap = fermer, J/K = message suivant/précédent, flèches, Tab) | Personnaliser (voir 0.6.2) | 0.6.2 | toujours |

## 0.6 Réglages (en partie)

**But** : adapter l'interface sans changer les règles du jeu.

| Id | Panneaux et données | Actions | Liens | Quand |
|---|---|---|---|---|
| 0.6.1 Information et affichage | Niveau d'information : Mots · Fourchettes · Chiffres (ch. 25) avec exemple en direct sur un attribut ; langue (deux à la sortie) | Choisir ; changer à tout moment | tous les écrans à estimations | toujours |
| 0.6.2 Accessibilité | Taille du texte, contrastes, palettes pour déficiences de vision des couleurs, réduction des animations, raccourcis clavier modifiables, « tout au clavier » | Curseurs/cases, rétablir | tous | toujours |
| 0.6.3 Match | Vitesse par défaut ; pause autorisée / **mode réaliste** (pause interdite) | Choisir | 16.2 | mode réaliste fixé au départ de la carrière (**à valider** : modifiable en cours de partie ?) |
| 0.6.4 Délégation par défaut | Les domaines délégables et leur état ; renvoie à 7.2 | Basculer | 7.2 | toujours |
| 0.6.5 Sauvegardes | Sauvegarde libre ; mode « ligne de temps unique » ; liste des sauvegardes (date, club, saison) ; sauvegarde automatique | Sauvegarder, charger, supprimer | 19.3 | toujours |
| 0.6.6 Contenus sensibles | Thèmes désactivables (ch. 23) : pots-de-vin, dopage, paris, discriminations, dettes cachées | Cocher/décocher | 2.9.3 | choisi à la création, modifiable (**à valider**) |
| 0.6.7 Textes | Option « modèle de langue local pour réécrire les textes » (ch. 18) ; le jeu n'en dépend jamais | Activer/désactiver, indiquer le chemin du modèle | 15.6 | toujours ; détail **à spécifier** |

Son et musique : le doc n'en parle pas, **à spécifier**.

## 0.8 Continuer

**But** : avancer jusqu'au prochain événement, en sachant ce qui peut bloquer.

| Id | Panneaux et données | Actions | Liens | Quand |
|---|---|---|---|---|
| 0.8 Bouton | Libellé dynamique : « Décider (n) » si n messages portent l'étiquette Décision ; « Continuer » sinon ; « Aller au vestiaire » puis « Entrer sur la pelouse » le jour de match ; « Reprendre » à la mi-temps (v5). Avance de Matin à Après-midi puis au jour suivant | Clic, Espace | 0.8.1, 16.1 | toujours |
| 0.8.1 Fenêtre « Ce qui bloque » | Liste des décisions en attente (objet, expéditeur, échéance) ; avertissement non bloquant pour : séance non réglée, composition vide, joueur indisponible aligné | « Ouvrir », « Continuer quand même » (**à valider** : les décisions bloquent-elles ?) | 2.9.1, 5.2, 6.1 | quand une décision ou une anomalie existe |
| 0.8.2 Arrêt sur événement | Raison de l'arrêt en une phrase : message important, blessure, offre reçue, fin de fenêtre, convocation, début de match | « Voir », « Continuer » | selon l'événement | quand l'avance s'arrête |
