# Que reprendre d'Out of the Park Baseball (OOTP) pour la progression, l'entraînement, les blessures, le scouting et le staff du jeu de foot ?

RÉPONSE COURTE : OOTP a six mécaniques qui manquent à `specs/progression/01-regles-progression.md` : focus de développement par joueur, programmes d'intersaison à issues incertaines, précision de scouting à facteurs multiples, blessures par zone avec staff de soin et de prévention, réglages de monde, séquelles de blessure. Elles se transposent au foot sans afficher de vérité si chaque effet sort en mots. Les valeurs chiffrées d'OOTP ne sont pas publiées : seules les mécaniques se reprennent, jamais les nombres.
ÉTABLI LE : 2026-12-21. OOTP est une référence de conception, pas une source du football réel : tout chiffre reste à sourcer par la Recherche football.

## Ce qui est vérifié (page lue) et ce qui ne l'est pas

Sources lues, par ordre de solidité :
- Wiki officiel, Player Development Lab : https://wiki.ootpdevelopments.com/index.php?title=OOTP_Baseball%3AScreens_and_Menus%2FPlayer_Development_Lab (lu, OOTP 25-26)
- Wiki officiel, Game Settings : https://wiki.ootpdevelopments.com/index.php?title=OOTP_Baseball%3AScreens_and_Menus%2FGame_Menu%2FGame_Settings (lu)
- Wiki officiel, Injuries, Fatigue, and Aging : https://wiki.ootpdevelopments.com/index.php?title=OOTP_Baseball%3AImportant_Game_Concepts%2FThe_Player_Model%2FInjuries%2C_Fatigue%2C_and_Aging (lu)
- Wiki officiel, Personnel Ratings and Tendencies : https://wiki.ootpdevelopments.com/index.php?title=OOTP_Baseball%3AImportant_Game_Concepts%2FThe_Personnel_Model%2FPersonnel_Ratings_and_Tendencies (lu)
- Wiki officiel, Scouting Directors : https://wiki.ootpdevelopments.com/index.php?title=OOTP_Baseball%3AImportant_Game_Concepts%2FThe_Scouting_Model%2FScouting_Directors (lu)
- Wiki officiel, OVR and POT : https://wiki.ootpdevelopments.com/index.php?title=OOTP_Baseball%3AScreens_and_Menus%2FPlayer_Profile%2FPlayer_Ratings%2FOVR_and_POT_Ratings (lu)
- Manuel OOTP 21, Scouting Players : https://manuals.ootpdevelopments.com/index.php?man=ootp21&page=scouting_players (lu)
- Manuel OOTP 23, Coach ratings : https://manuals.ootpdevelopments.com/index.php?man=ootp23&page=coach_ratings (lu)
- Manuel OOTP 24, Dealing with Injuries : https://manuals.ootpdevelopments.com/index.php?man=ootp24&page=dealing_with_injuries (lu)
- Billet des développeurs (guide « New Development Features », repris dans un message du fil) : https://forums.ootpdevelopments.com/showthread.php?p=5094002 (lu ; le texte d'origine n'y figure qu'en citation)
- Changelog d'une version : https://forums.ootpdevelopments.com/showthread.php?p=5171970 (lu : scouts « Favours Ability » / « Favours Tools »)
- Annonce de version : https://www.ootpdevelopments.com/?p=36695 (lu : Development Lab 2.0, nouveau modèle de scouting, rien sur les blessures)

AVIS DE JOUEURS, non vérifiés : https://forums.ootpdevelopments.com/showthread.php?p=5203417 (jeunes qui jouent trop tôt et accumulent des blessures ; « strength and conditioning » pour limiter) ; https://baseballreplayjournal.substack.com/p/injuries-and-aging-in-ootp (blog ; l'auteur confond lui-même un calcul, à ne pas citer pour des chiffres).

NON LUS : les fils des développeurs sur le nouveau système de scouting et sur le développement général (t=363170, t=352829, t=353138, t=354186) ne rendent que la navigation du forum. Les pages du manuel « development » et « injuries » n'existent pas sous les clés devinées. Conséquence : aucune formule de précision du scouting, aucune probabilité d'issue des programmes, aucune fourchette d'erreur ne sont publiées dans ce que j'ai lu.

## Les faits OOTP (vérifiés)

- F1. Focus de développement : curseurs par note dans l'onglet Development du joueur ; pour monter une note, il faut en baisser une autre (somme constante). Le milieu = l'ancienne influence des coachs. Un focus élevé améliore la progression, aide à conserver une note au maximum et à résister au déclin ; une note négligée se dégrade. « 10 points sous le milieu nuisent plus que 10 points au-dessus n'aident » (billet des développeurs).
- F2. Development Lab : ouvert intersaison et pré-saison ; places limitées (1 à 30, 8 par défaut en OOTP 26) ; programmes courts (4-5 semaines) et longs (4-5 mois) ; un même programme une fois par intersaison ; 5 jours pour annuler ; difficulté selon le programme, la personnalité, les coachs, les notes, l'âge et le poste ; 4 issues (mauvaise, aucune, réussie, exceptionnelle rare) ; l'exceptionnelle relève aussi le potentiel ; état quotidien (en difficulté, frustré, dans les temps, brillant) ; mise à jour de mi-parcours ; retirer un joueur en difficulté = même pénalité ; les blessés peuvent ne pas participer ; probabilités non publiées ; budget, coachs et moral « un peu » favorables.
- F3. Réglages de monde : vitesse de développement et de vieillissement (0,5 à 1,5, défaut 1), aléa du talent (autour de 100), blessures courtes et longues (de très basse à très haute), diagnostic retardé, historique de blessures masqué, fatigue des joueurs de position, précision du scouting (très basse à 100 % exacte), fréquence des rapports, notes de statistiques dans les rapports.
- F4. Précision du scouting : dépend de la note du directeur dans le domaine, du budget, de l'âge (« plus âgé = plus précis »), du nombre d'observations par l'équipe, et de l'appartenance du joueur à votre organisation. Domaines distincts : majeures, mineures, international, amateurs. Biais « favorise l'habileté » (potentiel d'après ce que le joueur sait déjà faire : plus de joueurs utilisables) ou « favorise les outils » (sommet théorique : plus de superstars). Changer de directeur change brutalement les notes affichées.
- F5. Staff : les coachs ont des notes d'enseignement par domaine ; les soigneurs ont soin et prévention par zone du corps, plus une récupération de fatigue ; les coachs et le staff ont une réputation. Leurs notes à eux ne sont jamais brouillées (« toujours leurs valeurs réelles ») ; on peut désactiver tout le système de coaching.
- F6. Blessures : prédisposition cachée ; plus d'exposition dans une zone déjà blessée ; état « du jour » (joue diminué, plus exposé) contre « absent » contre « fin de carrière » ; durée de quelques jours à plus d'un an ; une blessure grave peut abaisser des notes, temporairement ou en permanence ; diagnostic lu en plusieurs endroits ; décision du manager sur le blessé du jour (rien, remplaçant, liste des blessés).
- F7. Fatigue : repos perdu à chaque match, rendu chaque jour de repos ; passé un seuil, performance en baisse et risque accru ; réglable.
- F8. Lanceurs : points d'abus (charge cumulée non linéaire au-delà de 100 lancers) et « rouille » après absence. Hors sujet foot, mais le principe (non-linéarité de la charge) se transpose.
- F9. Voies de développement alternatives non visibles (puissance plus tard, contrôle plus tard) : changelog, réponse d'un développeur (p=5171970).

## Tableau de transposition

| Mécanique OOTP | Transposition foot | Pourquoi l'ajouter | Risque (vérité affichée ?) |
|---|---|---|---|
| F1 curseurs de focus à somme constante | Chaque joueur a 3 à 4 « axes » à répartir (physique, technique, mental, un poste) ; plus de poids = E plus haut sur l'axe, plus bas ailleurs ; négliger un axe accélère son déclin chez le vétéran | Décision réelle et lisible ; remplace l'axe unique de P18 ; le jeune et le vétéran ne se règlent pas pareil | Non si le résultat sort en mots du staff ; piège : « +2 en vitesse » affiché |
| F2 programme d'intersaison | Stage d'été et de pré-saison : places limitées, 4 issues (mauvaise, nulle, réussie, exceptionnelle rare), durée courte ou longue, retrait possible avec pénalité | Premier vrai pari de développement ; rareté de places donne des arbitrages | Moyen : l'« exceptionnelle » relève le plafond caché : n'en parler qu'en mots, jamais de plafond |
| F4 précision du scouting à facteurs | Erreur sur ce que le recruteur rapporte selon son domaine, son budget, l'âge du joueur, le nombre de vues, l'appartenance au club ; fourchettes en mots | Donne un sens à un réseau de recruteurs et au suivi dans le temps | Faible : l'erreur est cachée ; piège : afficher « fiabilité 70 % » |
| F4 biais « habileté » / « outils » | Un recruteur juge le potentiel d'après le niveau déjà montré, un autre d'après les qualités brutes ; changer de recruteur change les rapports | Même joueur, deux avis : vraie incertitude, vraie personnalité de staff | Faible ; à ne pas ranger en note unique |
| F5 + F6 soigneur par zone, prédisposition par zone | Soin et prévention par zone (cuisse, aine, genou, cheville) ; fragilité par zone selon l'historique ; le soigneur change durée et risque | Prolonge P34 (fragilité unique) et P39 (niveau unique du soigneur) | Moyen : la fragilité par zone reste cachée ; le soigneur ne parle qu'en mots |
| F6 « blessé du jour » | Palier entre apte et absent : le joueur peut jouer diminué, plus exposé, moins efficace | Le dilemme du chapitre 10 devient gradué ; prolonge P41 | Moyen : le mot « diminué » ne doit pas devenir un pourcentage |
| F3 réglages de monde | Vitesse de développement et de vieillissement, aléa du talent, fréquence de blessures courtes et longues, diagnostic retardé, fatigue : réglages de partie | Rejouabilité ; valeurs de départ de P4 deviennent des réglages visibles ; test de Raphaël facile (tout neutre = référence) | Faible : ce sont des réglages, pas des valeurs de joueurs |
| F6 séquelles de blessure grave | Après croisé ou autre blessure grave, baisse possible et partielle d'attributs ; fin de carrière rare | Donne un poids réel à la blessure grave (P44 n'en met aucun) | Élevé : sans source foot lue, risque d'invention ; à sourcer d'abord |
| F8 charge cumulée non linéaire | Au-delà d'un seuil de minutes ou de matchs cumulés, risque et fatigue de fond montent plus vite (jeune surutilisé) | Rend P26 et P29 moins linéaires ; avis de joueurs sur les jeunes qui s'abîment | Moyen : forme de la courbe sans source football (S9-B) |
| F2 suivi quotidien et mi-parcours | Rapport d'étape du staff (« en difficulté », « dans les temps », « brillant ») | Le joueur agit pendant le stage, pas seulement à la fin | Moyen : le mot suit l'état caché ; bruit obligatoire |
| F9 voies de développement cachées | Trajectoires individuelles (physique tôt, technique tard) décalant les courbes de P5 | Variété entre joueurs ; prolonge `maturite` | Faible ; ne jamais nommer la voie |

## Propositions classées (10 au plus)

1. **Focus de développement par joueur** (F1). Remplace l'axe unique de P18 par une répartition à somme constante, asymétrie (négliger coûte plus que cibler ne rapporte). Spec progression, section 2. Garde-fou : mots seulement.
2. **Programmes d'intersaison à places limitées** (F2). Quatre issues, difficulté selon âge, personnalité, coach ; le résultat n'est pas un nombre. Spec progression, section 2 (après la décision sur le poids de l'entraînement) ; calendrier : chapitre 9.
3. **Scouting à erreur multi-facteurs** (F4). Recruteur, budget, âge, nombre de vues, appartenance au club, domaine (pays, jeunes, pros). Hors périmètre de la progression : chapitre 11 et spec recrutement ; la progression fournit la vraie valeur cachée.
4. **Biais « habileté / qualités brutes » des recruteurs** (F4, F9). Personnalité de staff qui donne deux avis sur le même joueur. Chapitres 11 et staff.
5. **Blessures par zone et soigneur par zone** (F5, F6). Remplace `fragilite` et `n` uniques par une liste de zones. Spec progression, section 4 ; staff pour le soigneur.
6. **Palier « diminué »** (F6). Complète P41 : trois états (apte, diminué, absent). Section 4 ; le moteur lit seulement les attributs effectifs (P27).
7. **Réglages de monde de progression** (F3). Vitesse de développement et de vieillissement, aléa, fréquence de blessures, diagnostic retardé. Section 0 (P4) ; l'écran des réglages relève du chapitre des options.
8. **Rapports d'étape de stage et de saison** (F2). Mots de l'adjoint, avec bruit. Section « Ce que le joueur voit » ; messagerie : chapitre sur l'interface.
9. **Trajectoires individuelles cachées** (F9). Décalage des courbes physique et technique par joueur, au-delà de `maturite`. Section 1 ; génération des joueurs : spec monde.
10. **Séquelles et fin de carrière par blessure** (F6) et **charge cumulée non linéaire** (F8). À ne coder qu'après lecture de sources foot (Recherche football) ; sinon rester à P44 (aucun effet).

Hors de la progression : moral et vestiaire après échec de stage (chapitre 14, déjà lié aux 5 jours d'OOTP « un échec touche légèrement le moral »), budget de scouting et de développement (chapitre finances), page de profil des staffs et réputation (chapitre staff), liste d'ajouts au doc : Raphaël a invité les équipes à en proposer, ces 10 points en sont.

## Ce qui varie

OOTP est une simulation de baseball : lanceurs, repêchage, ligues mineures, et non un football à ligues ouvertes avec centres de formation. Les ligues mineures qui « cachent » les amateurs pendant 3 ans (avis de joueur) n'ont pas d'équivalent exact. Les versions changent (OOTP 21 à 26) : les valeurs par défaut citées sont de 25-26.

## Ce que ça implique pour le jeu

Un repère par mécanique, pas un chiffre : le focus et les programmes ajoutent des E_a (P16) bornés comme aujourd'hui (0,5 à 1,3, plafond 1,5 en individuel) ; le scouting ne touche pas aux attributs réels ; le soigneur par zone ajoute des multiplicateurs à M_T (P34) sans changer le catalogue. À ajouter aux V1 à V40 de la spec : toute valeur d'un focus ou d'un programme est « sans source » (aucune probabilité OOTP publiée).

## Ce qu'on n'a pas pu établir

Formules de précision du scouting et marges d'erreur ; probabilités des issues du lab ; poids exact du coach ; effets de l'âge sur les blessures dans OOTP (le wiki ne dit rien) ; comportement de l'équilibre entre focus et âge. Il faudrait lire le fil des développeurs sur le nouveau scouting (inaccessible) et le manuel « Scouting Reports » et « Scouting Budgets ».
